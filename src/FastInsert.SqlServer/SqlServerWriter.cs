using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace FastInsert.SqlServer
{
    public abstract class SqlServerWriter<TRow> : IDataWriter<TRow>, IDisposable
    {
        private readonly int _batchSize;

        private List<TRow> _batch;
        private SqlBulkCopy _sqlBulkCopy;

        protected SqlServerWriter(
            int batchSize,
            string tableName,
            SqlConnection connection,
            Action<SqlBulkCopy> configureMappings)
        {
            _batchSize = batchSize;
            _batch = new List<TRow>(batchSize);

            _sqlBulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, null);

            _sqlBulkCopy.DestinationTableName = tableName;
            _sqlBulkCopy.BatchSize = batchSize;
            _sqlBulkCopy.EnableStreaming = true;

            configureMappings(_sqlBulkCopy);
        }

        public async ValueTask WriteAsync(TRow row, CancellationToken cancellationToken)
        {
            _batch.Add(row);

            if (_batch.Count < _batchSize)
            {
                return;
            }

            using (var reader = CreateDataReader(_batch))
            {
                await _sqlBulkCopy.WriteToServerAsync(reader, cancellationToken);
            }

            _batch.Clear();
        }

        public async ValueTask FlushAsync(CancellationToken cancellationToken)
        {
            if (_batch.Count == 0)
            {
                return;
            }

            using (var reader = CreateDataReader(_batch))
            {
                await _sqlBulkCopy.WriteToServerAsync(reader, cancellationToken);
            }

            _batch = null;
        }

        protected abstract IDataReader CreateDataReader(IReadOnlyList<TRow> data);

        public void Dispose()
        {
            _batch = null;

            if (_sqlBulkCopy != null)
            {
                ((IDisposable)_sqlBulkCopy).Dispose();
                _sqlBulkCopy = null;
            }
        }
    }
}