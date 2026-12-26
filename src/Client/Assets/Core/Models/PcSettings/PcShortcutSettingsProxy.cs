// PORTED_CLASS: Assets.Core.Models.PcSettings.PcShortcutSettingsProxy
using Assets.Core.Manager;

namespace Assets.Core.Models.PcSettings
{
    public class PcShortcutSettingsProxy
    {
        private readonly GameManager _manager;
        private readonly bool _defaultState;

        // PORTED_RVA: 0x5cbd978
        public bool IsShortcutsEnabled => _manager.InputController.IsShortcutsEnabled;

        // PORTED_RVA: 0x5cbcdd8
        public PcShortcutSettingsProxy(GameManager manager)
        {
            _manager = manager;
            _defaultState = manager.InputController.IsShortcutsEnabled.GetDefaultState();
        }

        // PORTED_RVA: 0x5cbd9a0
        public void SetShortcutsEnabled(bool value)
        {
            _manager.InputController.SetShortcutsEnable(value);
        }

        // PORTED_RVA: 0x5cbd9cc
        public void ResetToDefaults()
        {
            _manager.InputController.SetShortcutsEnable(_defaultState);
        }

        // PORTED_RVA: 0x5cbd924
        public bool IsDefaultSettings()
        {
            return _defaultState == _manager.InputController.IsShortcutsEnabled;
        }
    }
}
