// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionMissionContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _rectTransform;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelController _permanentReward;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelController _simpleReward;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _progressBarGo;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _timerGo;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _button;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject _selectedState;
        // PORTED_RVA: 0x51875b0
        public float PositionX => _rectTransform.anchoredPosition.x + _rectTransform.sizeDelta.x * -0.5f;

        // PORTED_RVA: 0x51875fc
        public global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelController PermanentReward => _permanentReward;

        // PORTED_RVA: 0x5187604
        public global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelController SimpleReward => _simpleReward;

        // PORTED_RVA: 0x518760c
        public global::UnityEngine.UI.Button Button => _button;

        // PORTED_RVA: 0x5187614
        public void SetActive(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, isActive);

        // PORTED_RVA: 0x5187620
        public void SetTimerState(bool state) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_timerGo, state);

        // PORTED_RVA: 0x518762c
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x5187648
        public void SetActiveProgressBar(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_progressBarGo, isActive);

        // PORTED_RVA: 0x5187654
        public void SetSelected(bool isSelected) => _selectedState.State = isSelected ? 1 : 0;

        // PORTED_RVA: 0x5187674
        public ExpeditionMissionContainer() { }
    }
}
