// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionMissionPanelContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateImage _rewardAvailableState;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _level;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _progressLine;
        // PORTED_RVA: 0x51883c0
        public void SetActive(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, isActive);

        // PORTED_RVA: 0x51883cc
        public void SetRewardAvailableStare(bool value, bool completed) => _rewardAvailableState.State = completed ? (value ? 2 : 1) : 0;

        // PORTED_RVA: 0x51883fc
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x5188418
        public void SetLevel(int level)
        {
            if (_level != null)
            {
                _level.text = level.ToString();
            }
        }

        // PORTED_RVA: 0x51884b4
        public void SetProgressLine(float progress) => _progressLine.fillAmount = progress;

        // PORTED_RVA: 0x51884cc
        public ExpeditionMissionPanelContainer() { }
    }
}
