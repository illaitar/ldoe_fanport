// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.ShortcutsEnabledStateHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public readonly struct ShortcutsEnabledStateHandler
    {
        private readonly bool _isShortcutsEnabled;
        private const bool _defaultEnabledState = false;

        // PORTED_RVA: 0x4a864ac
        public ShortcutsEnabledStateHandler(bool value)
        {
            _isShortcutsEnabled = value;
        }

        // PORTED_RVA: 0x4a864b4
        public bool GetDefaultState()
        {
            return _defaultEnabledState;
        }

        // PORTED_RVA: 0x4a85e0c
        public static implicit operator global::Assets.Core.Game.Battle.InputModule.ShortcutsEnabledStateHandler(bool value)
        {
            return new global::Assets.Core.Game.Battle.InputModule.ShortcutsEnabledStateHandler(value);
        }

        // PORTED_RVA: 0x4a864bc
        public static implicit operator bool(global::Assets.Core.Game.Battle.InputModule.ShortcutsEnabledStateHandler value)
        {
            return value._isShortcutsEnabled;
        }
    }
}
