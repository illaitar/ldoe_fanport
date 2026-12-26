// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class EventTimerContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Label;
        public global::TMPro.CustomText TimerText;
        public global::TMPro.CustomText FinishText;
        public global::Assets.Core.Any.Tween.ColorAnimationCustomText TimerAnimation;
        public global::TMPro.CustomText PointsText;
        public global::UnityEngine.UI.Image Separator;
        public global::UnityEngine.UI.Image PointsIcon;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerTipsController TimerTipsController;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateGroup TimerViewState;

        // PORTED_RVA: 0x4cdb020
        public EventTimerContainer()
        {
        }
    }
}
