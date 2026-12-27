// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.GetRewardsQueueDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager.ModelViews;
using Core.Game.Shop.Controllers.Abonement;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public sealed class GetRewardsQueueDialogController : ModalDialogController
    {
        private enum ButtonsState
        {
            NextRewards = 0,
            GoToInbox = 1,
        }

        [SerializeField]
        private ScrollRect _scrollRect;
        [SerializeField]
        private StateElementBase _rewardBlocksState;
        [SerializeField]
        private StateElementBase _commonRewardsLayoutState;
        [SerializeField]
        private GameObject _blueprintsTitle;
        [SerializeField]
        private Localize _firstBlockRewardsTitle;
        [SerializeField]
        private List<ShopAbonementGetRewardItemController> _blueprintRewardsCellsControllers;
        [SerializeField]
        private GameObject _commonTitle;
        [SerializeField]
        private List<ShopAbonementGetRewardItemController> _rewardsCellsControllers;
        [SerializeField]
        private int _maxRewardsCountOnScreen = 28;
        [SerializeField]
        private Localize _label;
        [SerializeField]
        private GameObject _waitGameObject;
        [Space]
        [SerializeField]
        private StateElementBase _buttonsState;
        [SerializeField]
        private GameObject _buttonsPanelGo;
        [SerializeField]
        private Button _nextButton;
        [SerializeField]
        private Button _inboxButton;
        [Space]
        [SerializeField]
        private LabelNotifyController _failNotification;
        private readonly WaitForSeconds _animationDelay = new WaitForSeconds(0.05f);
        private readonly WaitForSeconds _hideDelay = new WaitForSeconds(0.4f);
        private readonly WaitForSeconds _endDelay = new WaitForSeconds(0.4f);
        private const string ShowAnimationName = "ShopAbonementReward";
        private const string HideAnimationName = "ShopAbonementReward_Hide";
        private Coroutine _animationCoroutine;
        private Coroutine _hideCoroutine;
        private IGetRewardExecutor _executorController;
        private SimpleCancellationToken _cancellationToken;
        private string _notifyTerm;

        // PORTED_RVA: 0x4dedb9c
        // PORTED_RVA: 0x4dedc38
        public event Action RewardsAwarded;

        // PORTED_RVA: 0x4dedcd4
        // PORTED_RVA: 0x4dedd70
        public event Action InboxButtonClick;

        // PORTED_RVA: 0x4dede0c
        protected override string AppearAnimation => "BattlePassRewardOpen";

        // PORTED_RVA: 0x4dede4c
        protected override string HideAnimation => "BattlePassRewardClose";

        // PORTED_RVA: 0x4dede8c
        protected override void OnInit()
        {
            base.OnInit();
            _nextButton.onClick.AddListener(OnNextButtonClick);
            _inboxButton.onClick.AddListener(OnInboxButtonClick);
        }

        // PORTED_RVA: 0x4dedf80
        protected override void OnShow()
        {
            base.OnShow();
            HideAllRewards();
            SetupFromParams();
            _waitGameObject.SetSafeActive(true);
            _blueprintsTitle.SetSafeActive(false);
            _commonTitle.SetSafeActive(false);
            _nextButton.interactable = false;
            _inboxButton.interactable = true;
            AwardExecutorRewards();
            _manager.SoundManager.PlaySound("sounds_ui_rewards_take_all");
        }

        // PORTED_RVA: 0x4dee058
        private void HideAllRewards()
        {
            foreach (ShopAbonementGetRewardItemController cell in _blueprintRewardsCellsControllers)
            {
                cell.Dispose();
            }
            foreach (ShopAbonementGetRewardItemController cell in _rewardsCellsControllers)
            {
                cell.Dispose();
            }
        }

        // PORTED_RVA: 0x4dee258
        private void SetupFromParams()
        {
            _executorController = GetExecutor();
            _executorController.Activate();
            _cancellationToken = new SimpleCancellationToken();
            _label.Term = GetParam<string>("label");
            string firstBlockTitle = GetParam<string>("first_block_rewards_title_term");
            if (!string.IsNullOrEmpty(firstBlockTitle))
            {
                _firstBlockRewardsTitle.Term = firstBlockTitle;
            }
            _notifyTerm = GetParam("notify_term", "subscription_window_take_rewards_label");
            _buttonsPanelGo.SetSafeActive(GetParam("show_buttons", true));
        }

        // PORTED_RVA: 0x4dee53c
        private IGetRewardExecutor GetExecutor()
        {
            IDictionary<string, object> executorNode = GetParam<IDictionary<string, object>>("executor_node");
            if (executorNode == null)
            {
                return GetParam<IGetRewardExecutor>("executor");
            }
            return FactoryManager.Factory.Build<IGetRewardExecutorDescription>(executorNode.GetString("type", string.Empty), executorNode).GetRewardExecutor(_manager);
        }

        // PORTED_RVA: 0x4dee494
        private async void AwardExecutorRewards()
        {
            (IEither<IValue, IValue> result, IEnumerable<SingleRewardInfo> rewards) = await _executorController.Award();
            if (_cancellationToken.IsCancelled)
            {
                return;
            }
            if (result.IsRight)
            {
                OnCompleted(rewards);
            }
            else
            {
                OnInterrupted(rewards);
            }
        }

        // PORTED_RVA: 0x4dee78c
        private void TurnOffCells()
        {
            foreach (ShopAbonementGetRewardItemController cell in _blueprintRewardsCellsControllers)
            {
                cell.TurnOff();
            }
            foreach (ShopAbonementGetRewardItemController cell in _rewardsCellsControllers)
            {
                cell.TurnOff();
            }
        }

        // PORTED_RVA: 0x4dee984
        private void OnInterrupted(IEnumerable<SingleRewardInfo> rewards)
        {
            PrepareToAnimate(rewards);
            ShowNotification(LocalizationManager.GetTermTranslation(_manager.Player.TrophyRoad.Description.FailClaimRewardsTerm));
            _buttonsState.State = _executorController.HasUnclaimedRewards
                ? (int)ButtonsState.NextRewards
                : (int)ButtonsState.GoToInbox;
            _nextButton.interactable = _executorController.HasUnclaimedRewards;
            RewardsAwarded?.Invoke();
        }

        // PORTED_RVA: 0x4def014
        private void OnCompleted(IEnumerable<SingleRewardInfo> rewards)
        {
            PrepareToAnimate(rewards);
            _buttonsState.State = _executorController.HasUnclaimedRewards
                ? (int)ButtonsState.NextRewards
                : (int)ButtonsState.GoToInbox;
            _nextButton.interactable = _executorController.HasUnclaimedRewards;
            RewardsAwarded?.Invoke();
        }

        // PORTED_RVA: 0x4def18c
        private void OnNextButtonClick()
        {
            if (!_executorController.HasUnclaimedRewards)
            {
                return;
            }
            _nextButton.interactable = false;
            if (_animationCoroutine == null && _hideCoroutine == null)
            {
                UpdateCells(_rewardsCellsControllers.Count);
                return;
            }
            TryStopCoroutine(_animationCoroutine);
            TryStopCoroutine(_hideCoroutine);
            TurnOffCells();
            _waitGameObject.SetSafeActive(true);
            _commonTitle.SetSafeActive(false);
            _blueprintsTitle.SetSafeActive(false);
            AwardExecutorRewards();
        }

        // PORTED_RVA: 0x4def3c0
        private void OnInboxButtonClick()
        {
            _inboxButton.interactable = false;
            Hide();
            InboxButtonClick?.Invoke();
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("inbox_dialog"));
            _manager.AnalyticsManager.CustomTrack(true, true, "inbox", "enter_reward_window", string.Empty, 1, string.Empty);
        }

        // PORTED_RVA: 0x4deebf8
        private void PrepareToAnimate(IEnumerable<SingleRewardInfo> awarded)
        {
            _waitGameObject.SetSafeActive(false);
            List<SingleRewardInfo> bluePrints = awarded.Where(reward => reward.RewardType > RewardType.Premium).ToList();
            List<SingleRewardInfo> commonRewards = awarded.Where(reward => reward.RewardType < RewardType.BluePrint).OrderBy(reward => reward.RewardType == RewardType.Premium).ToList();
            bool hasBlueprints = bluePrints.Any();
            bool hasCommon = commonRewards.Any();
            int blocksState;
            if (hasBlueprints && !hasCommon)
            {
                blocksState = 0;
            }
            else if (!hasBlueprints && hasCommon)
            {
                blocksState = 1;
            }
            else
            {
                blocksState = 2;
            }
            _rewardBlocksState.State = blocksState;
            _scrollRect.ScrollToTop();
            RewardsDrawer.CreateAndPrepareAnimationAbonementRewards(_manager, _blueprintRewardsCellsControllers, bluePrints);
            RewardsDrawer.CreateAndPrepareAnimationAbonementRewards(_manager, _rewardsCellsControllers, commonRewards);
            _commonRewardsLayoutState.State = RewardsDrawer.GetRewardsGridState(commonRewards.Count);
            AnimateCells(bluePrints.Count, commonRewards.Count);
        }

        // PORTED_RVA: 0x4def534
        private void AnimateCells(int bluePrintsCount, int commonRewardsCount)
        {
            TryStopCoroutine(_animationCoroutine);
            _blueprintsTitle.SetSafeActive(false);
            _commonTitle.SetSafeActive(false);
            _animationCoroutine = StartCoroutine(AnimationCellsRoutine(bluePrintsCount, commonRewardsCount));
        }

        // PORTED_RVA: 0x4def2ec
        private void TryStopCoroutine(Coroutine coroutine)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        // PORTED_RVA: 0x4def5b8
        private IEnumerator AnimationCellsRoutine(int bluePrintsCount, int commonRewardsCount)
        {
            int remainingSoundClicks = _maxRewardsCountOnScreen;
            _blueprintsTitle.SetSafeActive(bluePrintsCount > 0);
            for (int i = 0; i < bluePrintsCount; i++)
            {
                _blueprintRewardsCellsControllers[i].Animate(ShowAnimationName);
                remainingSoundClicks--;
                if (remainingSoundClicks > 0)
                {
                    _manager.SoundManager.PlaySound("sounds_gacha2_slot_clicks");
                    yield return _animationDelay;
                }
            }
            _commonTitle.SetSafeActive(commonRewardsCount > 0);
            for (int i = 0; i < commonRewardsCount; i++)
            {
                _rewardsCellsControllers[i].Animate(ShowAnimationName);
                remainingSoundClicks--;
                if (remainingSoundClicks > 0)
                {
                    _manager.SoundManager.PlaySound("sounds_gacha2_slot_clicks");
                    yield return _animationDelay;
                }
            }
            if (commonRewardsCount > 0)
            {
                ShowNotification(LocalizationManager.GetTermTranslation(_notifyTerm));
            }
            yield return _endDelay;
            _animationCoroutine = null;
            yield return null;
        }

        // PORTED_RVA: 0x4def2fc
        private void UpdateCells(int count)
        {
            TryStopCoroutine(_hideCoroutine);
            for (int i = 0; i < count; i++)
            {
                _rewardsCellsControllers[i].StopAnimation();
            }
            _hideCoroutine = StartCoroutine(UpdateCellsRoutine(count));
        }

        // PORTED_RVA: 0x4def660
        private IEnumerator UpdateCellsRoutine(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _rewardsCellsControllers[i].Animate(HideAnimationName);
            }
            yield return _hideDelay;
            _hideCoroutine = null;
            _nextButton.interactable = false;
            _waitGameObject.SetSafeActive(true);
            AwardExecutorRewards();
        }

        // PORTED_RVA: 0x4deef7c
        private void ShowNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x4def704
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4def70c
        private void DisposeExecutor()
        {
            if (_executorController != null)
            {
                _executorController.Deactivate();
                _executorController = null;
                _cancellationToken.Cancel();
            }
        }

        // PORTED_RVA: 0x4def7d8
        protected override void OnHide()
        {
            base.OnHide();
            DisposeExecutor();
            TurnOffCells();
        }

        // PORTED_RVA: 0x4def7fc
        public override void Dispose()
        {
            _nextButton.onClick.RemoveListener(OnNextButtonClick);
            _inboxButton.onClick.RemoveListener(OnInboxButtonClick);
            TryStopCoroutine(_animationCoroutine);
            TryStopCoroutine(_hideCoroutine);
            TurnOffCells();
            DisposeExecutor();
            base.Dispose();
        }

        // PORTED_RVA: 0x4def928
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4def9bc
        public GetRewardsQueueDialogController()
        {
        }
    }
}
