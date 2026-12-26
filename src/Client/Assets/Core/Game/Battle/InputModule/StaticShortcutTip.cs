// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.StaticShortcutTip
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class StaticShortcutTip : global::Assets.Core.Game.Battle.InputModule.ShortcutTip
    {
        // PORTED_RVA: 0x4aa56d4
        protected override void OnInit()
        {
            _inputSource.ShortcutsManager.RegisterShortcutTip(this);
        }

        // PORTED_RVA: 0x4aa56f8
        protected override void OnDispose()
        {
            _inputSource.ShortcutsManager.UnregisterShortcutTip(this);
        }

        // PORTED_RVA: 0x4aa571c
        public StaticShortcutTip()
        {
        }
    }
}
