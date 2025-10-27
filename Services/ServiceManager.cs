using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lingy
{
    public static class ServiceManager
    {
        private static readonly List<IAppService> _services = new();

        public static void Register(IAppService service)
        {
            if (!_services.Contains(service))
                _services.Add(service);
        }

        public static async Task StartAllAsync()
        {
            foreach (var service in _services)
                await service.StartAsync();
        }

        public static async Task StopAllAsync()
        {
            foreach (var service in _services.AsEnumerable().Reverse())
                await service.StopAsync();
        }
        public static T? GetService<T>() where T : class, IAppService
        {
            return _services.OfType<T>().FirstOrDefault();
        }
    }

}
