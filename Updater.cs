using Microsoft.Win32;

namespace Lingy
{
    public enum Status
    {
        Off,
        On,
        Auto
    }
    public static class Updater
    {
        private const string RegistryPath = @"Software\Lingy";
        private const string UpdateStatusName = "Update";

        public static Status IsNeedUpdate()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(RegistryPath))
            {
                if (key != null)
                {
                    var status = key.GetValue(UpdateStatusName) as int?;
                    if (status != null)
                    {
                        return (Status)status;
                    }
                }
            }
            return Status.Off; 
        }
    }
}
