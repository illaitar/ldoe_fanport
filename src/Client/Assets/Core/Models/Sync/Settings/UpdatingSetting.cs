// PORTED_CLASS: Assets.Core.Models.Sync.Settings.UpdatingSetting
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public abstract class UpdatingSetting : global::Assets.Core.Models.Sync.Settings.Setting
    {
        // PORTED_RVA: 0x5bab968
        // PORTED_RVA: 0x5baba04
        public event global::System.Action Updated;

        // PORTED_RVA: 0x5ba9c50
        protected UpdatingSetting()
        {
        }

        // PORTED_RVA: 0x5ba9f24
        public void CallUpdate() => Updated?.Invoke();
    }
}
