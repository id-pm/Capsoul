using System.Threading;
using System.Threading.Tasks;

namespace Lingy
{
    public interface IAppService
    {
        Task StartAsync(CancellationToken token = default);
        Task StopAsync(CancellationToken token = default);
        bool IsRunning { get; }
    }
}
