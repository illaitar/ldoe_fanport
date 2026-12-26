// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ActContainer : ExpandingActsItemContainer
    {
        [Space]
        [SerializeField]
        private Button _openButton;
        [SerializeField]
        private Button _premiumButton;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private StateGraphic _imageState;
        [Header("Open act")]
        [SerializeField]
        private Localize _name;
        [SerializeField]
        private Localize _longName;
        [SerializeField]
        private Localize _description;
        [SerializeField]
        private List<ActRewardCell> _rewardCells;
        [SerializeField]
        private StateGroup _openPremiumState;
        [Header("Locked act")]
        [SerializeField]
        private Localize _lockedName;
        [SerializeField]
        private Localize _lockedLongName;
        [SerializeField]
        private CustomText _lockedDescription;
        [Header("Close act")]
        [SerializeField]
        private Localize _closeName;
        [SerializeField]
        private Localize _closeLongName;
        [SerializeField]
        private Localize _closeDescription;
        [SerializeField]
        private StateGameObject _completeStamp;
        [SerializeField]
        private StateGroup _closePremiumState;
        [Header("Rewrads notify")]
        [SerializeField]
        private ActsAvailableRewardsNotify _rewardsNotify;

        // PORTED_RVA: 0x52d5748
        public Button OpenButton => _openButton;

        // PORTED_RVA: 0x52d5750
        public Button PremiumButton => _premiumButton;

        // PORTED_RVA: 0x52d5758
        public List<ActRewardCell> RewardCells => _rewardCells;

        // PORTED_RVA: 0x52d5760
        public ActsAvailableRewardsNotify RewardsNotify => _rewardsNotify;

        // PORTED_RVA: 0x52d5768
        public void SetTerms(string titleTerm, string longTitleTerm, string descriptionTerm)
        {
            _name.Term = titleTerm;
            _longName.Term = longTitleTerm;
            _description.SetTerm(descriptionTerm);
        }

        // PORTED_RVA: 0x52d57c0
        public void SetPremiumState(bool isPremium)
        {
            int state = isPremium ? 1 : 0;
            _closePremiumState.State = state;
            _openPremiumState.State = state;
        }

        // PORTED_RVA: 0x52d580c
        public void SetLockedTerms(string titleTerm, string longTitleTerm, string lockedText)
        {
            _lockedName.Term = titleTerm;
            _lockedLongName.Term = longTitleTerm;
            _lockedDescription.text = lockedText;
        }

        // PORTED_RVA: 0x52d5864
        public void SetCloseTerms(string titleTerm, string longTitleTerm, string lockedTerm)
        {
            _closeName.Term = titleTerm;
            _closeLongName.Term = longTitleTerm;
            _closeDescription.SetTerm(lockedTerm);
        }

        // PORTED_RVA: 0x52d58bc
        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x52d58d4
        public void SetImageState(int state)
        {
            _imageState.State = state;
        }

        // PORTED_RVA: 0x52d58f0
        public void SetCompleteState(int state)
        {
            _completeStamp.State = state;
        }

        // PORTED_RVA: 0x52d590c
        public void SetActivePremiumButton(bool isActive)
        {
            _premiumButton.gameObject.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x52d5938
        public ActContainer()
        {
        }
    }
}
