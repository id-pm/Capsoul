using System.Threading;
using System.Threading.Tasks;

namespace Capsoul.Services
{
    internal class UpdateService : IAppService
    {
        #region IAppService

        private bool _isRunning;
        public bool IsRunning => _isRunning;
        public async Task StartAsync(CancellationToken token = default)
        {
            if (_isRunning) return;

            _isRunning = true;
        }
        public async Task StopAsync(CancellationToken token = default)
        {
            if (!_isRunning) return;


            _isRunning = false;
        }
        #endregion


    }
}
