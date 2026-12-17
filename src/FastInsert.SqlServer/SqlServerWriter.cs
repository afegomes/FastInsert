using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace FastInsert.SqlServer
{
    public abstract class SqlServerWriter<T> : IDataWriter<T>, IDisposable
    {
        private readonly SqlBulkCopy _sqlBulkCopy;

        protected SqlServerWriter(
            int batchSize,
            string tableName,
            SqlConnection connection,
            Action<SqlBulkCopy> configureMappings)
        {
            _sqlBulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock, null);

            _sqlBulkCopy.DestinationTableName = tableName;
            _sqlBulkCopy.BatchSize = batchSize;
            _sqlBulkCopy.EnableStreaming = true;

            configureMappings(_sqlBulkCopy);
        }

        public async Task WriteAsync(IReadOnlyList<T> data, CancellationToken cancellationToken)
        {
            using (var reader = CreateDataReader(data))
            {
                await _sqlBulkCopy.WriteToServerAsync(reader, cancellationToken);
            }
        }

        protected abstract IDataReader CreateDataReader(IReadOnlyList<T> data);

        public void Dispose()
        {
            ((IDisposable)_sqlBulkCopy)?.Dispose();
        }
    }
}