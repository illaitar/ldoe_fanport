// DISABLED_SCOPE: Sync notify lock model (safe no-op, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Controllers.Skins
{
    public class NotifyLockModel
    {
        public bool IsLocked { get; set; }

        public NotifyLockModel()
        {
        }
    }
}
