// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardsInfoDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionRewardsInfoDialogContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _label;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _tips;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _characterSpeechTerm;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _timerLabel;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _expeditionTimerGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _expeditionTimer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _takerRewardsButton;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _currentRewardsRoot;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> _currentRewards;
        // PORTED_RVA: 0x518c530
        public global::UnityEngine.UI.Button TakeRewardsButton => _takerRewardsButton;

        // PORTED_RVA: 0x518c538
        public global::UnityEngine.RectTransform CurrentRewardsRoot => _currentRewardsRoot;

        // PORTED_RVA: 0x518c540
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> CurrentRewards => _currentRewards;

        // PORTED_RVA: 0x51892a0
        public void SetLabel(string label) => _label.SetTerm(label);

        // PORTED_RVA: 0x51892b8
        public void SetTips(string nextRewardsDescription) => _tips.SetTerm(nextRewardsDescription);

        // PORTED_RVA: 0x51892d0
        public void SetCharacterSpeech(string label) => _characterSpeechTerm.text = label;

        // PORTED_RVA: 0x51892e8
        public void SetTimerLabel(string label) => _timerLabel.SetTerm(label);

        // PORTED_RVA: 0x5189300
        public void SetExpeditionTimer(bool active, double time)
        {
            _expeditionTimerGo.SetActive(active);
            if (!active)
            {
                return;
            }

            _expeditionTimer.text = global::Utils.TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x518c548
        public ExpeditionRewardsInfoDialogContainer() { }
    }
}
