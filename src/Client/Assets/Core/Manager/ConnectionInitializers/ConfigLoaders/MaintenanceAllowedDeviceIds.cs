using System.Collections.Generic;

namespace Assets.Core.Manager.ConnectionInitializers.ConfigLoaders
{
    public class MaintenanceAllowedDeviceIds : IMaintenanceAllowedDeviceIds
    {
        private readonly HashSet<string> _allowedDeviceIds;

        public MaintenanceAllowedDeviceIds()
        {
            _allowedDeviceIds = new HashSet<string>();
        }

        public bool IsAllowed(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId))
            {
                return false;
            }
            return _allowedDeviceIds.Contains(deviceId);
        }
    }
}
