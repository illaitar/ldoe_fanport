// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneContainer
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class WheelOfFortuneContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject RootGo;
        public global::UnityEngine.CanvasGroup Group;
        public global::Assets.Core.Any.Tween.AlphaAnimation RootAnimation;
        public global::UnityEngine.UI.Button SpinButton;
        public global::UnityEngine.UI.Button CloseButton;
        public global::UnityEngine.CanvasGroup CloseButtonGroup;
        public global::Assets.Core.Game.UI.State.StateGroup BottomPanel;
        public global::TMPro.CustomText TimerText;
        public global::TMPro.CustomText AttemptsCounterText;

        // PORTED_RVA: 0x4c84b6c
        public WheelOfFortuneContainer()
        {
        }
    }
}
