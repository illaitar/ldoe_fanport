// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.SingleShortcutTipController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class SingleShortcutTipController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip ShortcutTip;
        [global::UnityEngine.SerializeField]
        private string _inputActionName;

        // PORTED_RVA: 0x4aa569c
        public void Init(global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource inputSource)
        {
            ShortcutTip.Init(inputSource, _inputActionName);
        }

        // PORTED_RVA: 0x4aa56b8
        public void Dispose()
        {
            ShortcutTip.Dispose();
        }

        // PORTED_RVA: 0x4aa56cc
        public SingleShortcutTipController()
        {
        }
    }
}
