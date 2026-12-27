// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _expeditionLabel;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _expeditionDescription;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _blockedLabel;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _expeditionImage;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _missionsAmount;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> _rewards;
        // PORTED_RVA: 0x5185098
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> Rewards => _rewards;

        // PORTED_RVA: 0x51850a0
        public void SetActive(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, isActive);

        // PORTED_RVA: 0x51850ac
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x51850c8
        public void SetExpeditionLabel(string labelTerm) => _expeditionLabel.SetTerm(labelTerm);

        // PORTED_RVA: 0x51850e0
        public void SetExpeditionDescription(string descriptionTerm) => _expeditionDescription.SetTerm(descriptionTerm);

        // PORTED_RVA: 0x51850f8
        public void SetBlockedLabel(string labelTerm) => _blockedLabel.SetTerm(labelTerm);

        // PORTED_RVA: 0x5185110
        public void SetExpeditionImage(global::UnityEngine.Sprite sprite) => _expeditionImage.sprite = sprite;

        // PORTED_RVA: 0x5185128
        public void SetMissionsAmount(double currentMissionCount, double maxMissionCount) => _missionsAmount.text = string.Format("{0}/{1}", currentMissionCount, maxMissionCount);

        // PORTED_RVA: 0x51851e8
        public ExpeditionContainer() { }
    }
}
