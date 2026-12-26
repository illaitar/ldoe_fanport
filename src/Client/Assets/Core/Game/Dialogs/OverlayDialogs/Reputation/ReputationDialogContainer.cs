// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.TimerView.View;
using Extensions;
using Framework.Legacy.Core.Either;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationDialogContainer : MonoBehaviour
    {
        private enum QuestState
        {
            NoQuest = 0,
            Locked = 1,
            InProgress = 2,
        }

        private enum PremiumLayoutState
        {
            NoPremium = 0,
            PremiumUnavailable = 1,
            PremiumAvailable = 2,
        }

        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private Image _titleIcon;
        [SerializeField]
        private Image _portraitIcon;
        [SerializeField]
        private Image _backgroundIcon;
        [SerializeField]
        private CustomText _questComment;
        [SerializeField]
        private StateGroup _questLockState;
        [SerializeField]
        private CustomText _questTaskTipText;
        [SerializeField]
        private CustomText _questLockText;
        [SerializeField]
        private GameObject _taskCounterRoot;
        [SerializeField]
        private CustomText _taskCounterText;
        [SerializeField]
        private Image _currentLevelIcon;
        [SerializeField]
        private CustomText _currentLevelText;
        [SerializeField]
        private CustomText _currentLevelExperienceText;
        [SerializeField]
        private Image _currentLevelExperienceFill;
        [SerializeField]
        private RectTransform _rewardsRoot;
        [SerializeField]
        private HorizontalLayoutGroup _rewardsLayout;
        [SerializeField]
        private ScrollRect _rewardsScroll;
        [SerializeField]
        private LineScrollAnimationController _lineScrollAnimationController;
        [SerializeField]
        private GameObject _nextBestRewardRoot;
        [SerializeField]
        private Button _nextBestRewardButton;
        [SerializeField]
        private CustomText _nextBestRewardLevelText;
        [SerializeField]
        private CustomText _nextBestRewardCaptionText;
        [SerializeField]
        private Image _nextBestRewardIcon;
        [SerializeField]
        private Button _claimAllButton;
        [SerializeField]
        private CustomText _claimAllCaptionText;
        [SerializeField]
        private CustomText _claimAllCostText;
        [SerializeField]
        private Button _buyPremiumButton;
        [SerializeField]
        private CustomText _buyPremiumCaptionText;
        [SerializeField]
        private CustomText _premiumPurchasedCaptionText;
        [SerializeField]
        private Image _buyPremiumIcon;
        [SerializeField]
        private StateElementBase _premiumLayoutState;
        [SerializeField]
        private Button _tutorialButton;
        [SerializeField]
        private AdsButtonContainer _adsButton;
        [SerializeField]
        private CustomText _adsAmountText;
        [SerializeField]
        private Image _adsIcon;
        [SerializeField]
        private GameObject _adsContainer;
        [SerializeField]
        private GameObject _adsCurrencyContainer;
        [SerializeField]
        private TimerView _seasonTimerView;

        private readonly Queue<ReputationRewardCellsGroupContainer> _rewardGroupsPool =
            new Queue<ReputationRewardCellsGroupContainer>();

        // PORTED_RVA: 0x4f575f8
        public Button TutorialButton => _tutorialButton;

        // PORTED_RVA: 0x4f57600
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x4f57608
        public Button NextBestRewardButton => _nextBestRewardButton;

        // PORTED_RVA: 0x4f57610
        public Button ClaimAllButton => _claimAllButton;

        // PORTED_RVA: 0x4f57618
        public Button BuyPremiumButton => _buyPremiumButton;

        // PORTED_RVA: 0x4f57620
        public AdsButtonContainer AdsButton => _adsButton;

        // PORTED_RVA: 0x4f57628
        public GameObject AdsContainer => _adsContainer;

        // PORTED_RVA: 0x4f57630
        public GameObject AdsCurrencyContainer => _adsCurrencyContainer;

        // PORTED_RVA: 0x4f57638
        public ScrollRect RewardsScroll => _rewardsScroll;

        // PORTED_RVA: 0x4f57640
        public LineScrollAnimationController LineScrollAnimationController => _lineScrollAnimationController;

        // PORTED_RVA: 0x4f57648
        public TimerView SeasonTimerView => _seasonTimerView;

        // PORTED_RVA: 0x4f57650
        public void RebuildRewardsLayout()
        {
            _rewardsLayout.CalculateLayoutInputHorizontal();
            _rewardsLayout.SetLayoutHorizontal();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rewardsRoot);
            Canvas.ForceUpdateCanvases();
        }

        // PORTED_RVA: 0x4f56aec
        public void SetTitle(string titleTerm, Sprite titleIcon)
        {
            _title.text = LocalizationManager.GetTermTranslation(titleTerm);
            _titleIcon.sprite = titleIcon;
        }

        // PORTED_RVA: 0x4f567a4
        public void SetAdsCountText(int adsCount)
        {
            _adsAmountText.text = string.Format("+{0}", adsCount);
        }

        // PORTED_RVA: 0x4f56838
        public void SetAdsIcon(Sprite levelIcon)
        {
            _adsIcon.sprite = levelIcon;
        }

        // PORTED_RVA: 0x4f56ba8
        public void SetBackground(Sprite portraitIcon, Sprite backgroundIcon)
        {
            _portraitIcon.sprite = portraitIcon;
            _backgroundIcon.sprite = backgroundIcon;
        }

        // PORTED_RVA: 0x4f56be8
        public void SetNextBestRewardCaption(string captionTerm)
        {
            _nextBestRewardCaptionText.text = LocalizationManager.GetTermTranslation(captionTerm);
        }

        // PORTED_RVA: 0x4f576e8
        public void SetQuestLockState(string textTerm, bool? isQuestInProgress)
        {
            _questComment.text = LocalizationManager.GetTermTranslation(textTerm);
            QuestState state = !isQuestInProgress.HasValue
                ? QuestState.NoQuest
                : (isQuestInProgress.Value ? QuestState.InProgress : QuestState.Locked);
            _questLockState.State = (int)state;
        }

        // PORTED_RVA: 0x4f577f8
        public void SetQuestTaskTip(string textTerm, bool isQuestInProgress)
        {
            CustomText targetText = isQuestInProgress ? _questTaskTipText : _questLockText;
            targetText.text = LocalizationManager.GetTermTranslation(textTerm);
        }

        // PORTED_RVA: 0x4f578b0
        public void SetTaskCount(ValueTuple<int, int>? taskCount)
        {
            if (!taskCount.HasValue)
            {
                _taskCounterRoot.SetSafeActive(false);
                return;
            }

            _taskCounterRoot.SetSafeActive(true);
            _taskCounterText.SetText(string.Format("{0}/{1}", taskCount.Value.Item1, taskCount.Value.Item2));
        }

        // PORTED_RVA: 0x4f579d4
        public void SetCurrentLevelExperience(string levelText, Sprite levelIcon, ValueTuple<float, float, float> experience)
        {
            _currentLevelText.SetText(levelText);
            _currentLevelIcon.sprite = levelIcon;
            _currentLevelExperienceText.SetText(string.Format("{0}/{1}", experience.Item1, experience.Item2));
            _currentLevelExperienceFill.fillAmount = experience.Item3;
        }

        // PORTED_RVA: 0x4f57adc
        public void SetNextBestReward(ValueTuple<string, Sprite>? info)
        {
            if (!info.HasValue)
            {
                _nextBestRewardRoot.SetSafeActive(false);
                return;
            }

            _nextBestRewardRoot.SetSafeActive(true);
            _nextBestRewardLevelText.SetText(info.Value.Item1);
            _nextBestRewardIcon.sprite = info.Value.Item2;
        }

        // PORTED_RVA: 0x4f5330c
        public void SetClaimAllRewardsButton(string captionTerm, int rewardsCount)
        {
            _claimAllButton.interactable = rewardsCount > 0;
            _claimAllCaptionText.text = LocalizationManager.GetTermTranslation(captionTerm);
            _claimAllCostText.text = rewardsCount > 0 ? string.Format("({0})", rewardsCount) : string.Empty;
        }

        // PORTED_RVA: 0x4f53440
        public void SetBuyPremiumButton(IEither<ValueTuple<bool, string>, ValueTuple<string, Sprite>> info)
        {
            PremiumLayoutState state;
            if (info.IsRight)
            {
                state = PremiumLayoutState.PremiumAvailable;
            }
            else if (info.AsLeft.Item1)
            {
                _premiumPurchasedCaptionText.text = LocalizationManager.GetTermTranslation(info.AsLeft.Item2);
                state = PremiumLayoutState.PremiumUnavailable;
            }
            else
            {
                state = PremiumLayoutState.NoPremium;
            }

            _premiumLayoutState.State = (int)state;
            if (info.IsRight)
            {
                _buyPremiumCaptionText.text = LocalizationManager.GetTermTranslation(info.AsRight.Item1);
                _buyPremiumIcon.sprite = info.AsRight.Item2;
            }
            else
            {
                _premiumPurchasedCaptionText.text = LocalizationManager.GetTermTranslation(info.AsLeft.Item2);
            }
        }

        // PORTED_RVA: 0x4f57ba8
        public ReputationRewardCellsGroupContainer CreateRewardGroupContainer(ReputationRewardCellsGroupContainer groupContainerPrefab)
        {
            if (_rewardGroupsPool.Count > 0)
            {
                ReputationRewardCellsGroupContainer pooled = _rewardGroupsPool.Dequeue();
                pooled.gameObject.SetSafeActive(true);
                return pooled;
            }

            return Instantiate(groupContainerPrefab, _rewardsRoot);
        }

        // PORTED_RVA: 0x4f57c8c
        public void ReleaseRewardGroups()
        {
            foreach (ReputationRewardCellsGroupContainer container in _rewardsRoot.GetComponentsInChildren<ReputationRewardCellsGroupContainer>())
            {
                container.gameObject.SetSafeActive(false);
                container.RewardProgressAnimationContainer.StopProgressAnimation();
                container.RewardProgressAnimationContainer.ProgressBarImage.fillAmount = 0f;
                container.transform.SetAsLastSibling();
                _rewardGroupsPool.Enqueue(container);
            }
        }

        // PORTED_RVA: 0x4f57dbc
        public ReputationDialogContainer()
        {
        }
    }
}
