// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineContainer
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class SlotMachineContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        public global::UnityEngine.Transform RootTransform;
        public global::UnityEngine.CanvasGroup Group;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.AlphaAnimation RootAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button SpinButton;
        public global::UnityEngine.UI.Button AutoSpinButton;
        public global::UnityEngine.UI.Button StopAutoSpinButton;
        public global::UnityEngine.UI.Button IncBetButton;
        public global::UnityEngine.UI.Button DecBetButton;
        public global::UnityEngine.UI.Button CloseButton;
        public global::UnityEngine.UI.Button AddCoinsButton;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.CanvasGroup CloseButtonGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject SpinButtonGo;
        public global::UnityEngine.GameObject StopAutoSpinButtonGo;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText BetAmount;
        public global::TMPro.CustomText AutoSpinButtonText;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.CounterAnimation CounterAnimation;
        public global::Assets.Core.Any.Tween.ScaleAnimation CoinsScaleAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color AutoSpinColor;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Models.QuestsNew.View.QuestsListViewController QuestsListViewController;

        // PORTED_RVA: 0x4c9b03c
        // PORTED_RVA: 0x4c9b044
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase DropChanceState { get; private set; }

        // PORTED_RVA: 0x4c9b04c
        // PORTED_RVA: 0x4c9b054
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.UI.Button DropChanceInfoButton { get; private set; }

        // PORTED_RVA: 0x4c9b05c
        public SlotMachineContainer()
        {
        }
    }
}
