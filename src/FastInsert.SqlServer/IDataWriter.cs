using System.Threading;
using System.Threading.Tasks;

namespace FastInsert.SqlServer
{
    public interface IDataWriter<in TRow>
    {
        ValueTask WriteAsync(TRow row, CancellationToken cancellationToken);
    }
}