// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar.DangerLevelBarContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar
{
    public class DangerLevelBarContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        public global::Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar.DangerLevelBarSpringAnimator Animator;
        public global::TMPro.CustomText CurrentDangerLevelLabel;
        public global::Assets.Core.Any.Tween.AlphaAnimation ShowAnimation;

        // PORTED_RVA: 0x4cf1258
        public DangerLevelBarContainer()
        {
        }
    }
}
