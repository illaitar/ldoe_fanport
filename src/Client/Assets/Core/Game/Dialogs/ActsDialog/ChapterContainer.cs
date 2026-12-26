// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ChapterContainer
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ChapterContainer : ExpandingActsItemContainer
    {
        [Space]
        [SerializeField]
        private Image _image;
        [SerializeField]
        private StateGraphic _imageState;
        [Header("Open chapter")]
        [SerializeField]
        private MissionsController _missionController;
        [Header("Locked chapter")]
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
        private StateGameObject _completeStamp;
        [SerializeField]
        private ActRewardCell _rewardCell;
        [Header("Rewrads notify")]
        [SerializeField]
        private ActsAvailableRewardsNotify _rewardsNotify;

        // PORTED_RVA: 0x52dc2f0
        public ActRewardCell RewardCell => _rewardCell;

        // PORTED_RVA: 0x52dc2f8
        public MissionsController MissionController => _missionController;

        // PORTED_RVA: 0x52dc300
        public ActsAvailableRewardsNotify RewardsNotify => _rewardsNotify;

        // PORTED_RVA: 0x52dc308
        public void SetLockedTerms(string titleTerm, string longTitleTerm, string lockedText)
        {
            _lockedName.Term = titleTerm;
            _lockedLongName.Term = longTitleTerm;
            _lockedDescription.text = lockedText;
        }

        // PORTED_RVA: 0x52dc360
        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x52dc378
        public void SetImageState(int state)
        {
            _imageState.State = state;
        }

        // PORTED_RVA: 0x52dc394
        public void SetCloseTerms(string titleTerm, string longTitleTerm)
        {
            _closeName.Term = titleTerm;
            _closeLongName.SetTerm(longTitleTerm);
        }

        // PORTED_RVA: 0x52dc3d4
        public void SetCompleteState(int state)
        {
            _completeStamp.State = state;
        }

        // PORTED_RVA: 0x52dc3f0
        public ChapterContainer()
        {
        }
    }
}
