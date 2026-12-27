// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionsPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionsPanelContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _expeditionsRoot;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _expeditionTimerGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _expeditionTimer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _leftButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _rightButton;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGraphicColor _leftPanel;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGraphicColor _rightPanel;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _pointGo;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _pointsRoot;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _rewardsButton;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _rewardsAmount;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _missionsRoot;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _missionPrefab;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.ScrollRect _scrollRect;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> _missions;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _claimButtonNotification;
        // PORTED_RVA: 0x518fe74
        public global::UnityEngine.RectTransform ExpeditionsRoot => _expeditionsRoot;

        // PORTED_RVA: 0x518fe7c
        public global::UnityEngine.UI.Button LeftButton => _leftButton;

        // PORTED_RVA: 0x518fe84
        public global::UnityEngine.UI.Button RightButton => _rightButton;

        // PORTED_RVA: 0x518fe8c
        public global::UnityEngine.GameObject PointGo => _pointGo;

        // PORTED_RVA: 0x518fe94
        public global::UnityEngine.RectTransform PointsRoot => _pointsRoot;

        // PORTED_RVA: 0x518fe9c
        public global::UnityEngine.UI.Button RewardsButton => _rewardsButton;

        // PORTED_RVA: 0x518fea4
        public global::UnityEngine.RectTransform MissionsRoot => _missionsRoot;

        // PORTED_RVA: 0x518feac
        public global::UnityEngine.GameObject MissionPrefab => _missionPrefab;

        // PORTED_RVA: 0x518feb4
        public global::UnityEngine.UI.ScrollRect ScrollRect => _scrollRect;

        // PORTED_RVA: 0x518febc
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> Missions => _missions;

        // PORTED_RVA: 0x518f098
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x518eca0
        public void SetExpeditionTimer(bool active, double time)
        {
            _expeditionTimerGo.SetActive(active);
            if (!active)
            {
                return;
            }

            _expeditionTimer.text = global::Utils.TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x518e9b8
        public void SetNotification(bool state) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_claimButtonNotification, state);

        // PORTED_RVA: 0x518e8ec
        public void SetRewardsAmount(int amount, bool buttonTimeReady) => _rewardsAmount.text = amount <= 0 || !buttonTimeReady ? string.Empty : $"({amount})";

        // PORTED_RVA: 0x518f008
        public void SetInteractableLeftPanel(bool isInteractable)
        {
            _leftButton.interactable = isInteractable;
            _leftPanel.State = isInteractable ? 1 : 0;
        }

        // PORTED_RVA: 0x518f050
        public void SetInteractableRightPanel(bool isInteractable)
        {
            _rightButton.interactable = isInteractable;
            _rightPanel.State = isInteractable ? 1 : 0;
        }

        // PORTED_RVA: 0x518fec4
        public ExpeditionsPanelContainer() { }
    }
}
