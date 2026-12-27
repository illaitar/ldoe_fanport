// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogCard
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogCard : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly BirthdayDialogModelView _modelView;
        private readonly BirthdayDialogCardContainer _container;
        private readonly IDictionary<string, IRewardInfoModel> _models;
        private IRewardInfoModel _curInfoModel;
        private Action<BirthdayDialogCard> _claimAnimationEndedCallback;

        // PORTED_RVA: 0x5297bf8
        public BirthdayDialogCard(GameManager manager, BirthdayDialogModelView modelView, BirthdayDialogCardContainer container, IDictionary<string, IRewardInfoModel> models)
        {
            _manager = manager;
            _modelView = modelView;
            _container = container;
            _models = models;
        }

        // PORTED_RVA: 0x5297c6c
        protected override void OnActivate()
        {
            _container.CardButton.onClick.AddListener(OnCardClicked);
            _modelView.OpenButtonClicked += OnOpenButtonClicked;
            _modelView.RerollButtonClicked += OnRerollButtonClicked;
            _modelView.OnItemClicked += OnCardSelected;
            _modelView.TimerReset += OnItemsReset;
            _modelView.ItemsReset += OnItemsReset;
        }

        // PORTED_RVA: 0x529819c
        private void OnRerollButtonClicked()
        {
            if (_curInfoModel == null || _curInfoModel.Claimed)
            {
                return;
            }
            _container.ResetItemAnimation(RerollAnimationEnded, HalfRerollAnimationPlayed);
        }

        // PORTED_RVA: 0x5298500
        private void HalfRerollAnimationPlayed()
        {
            _modelView.CallRefreshedItemsHalfAnimated(this);
        }

        // PORTED_RVA: 0x529854c
        private void OnCardSelected(BirthdayDialogCard item)
        {
            if (_curInfoModel == null || item == this || _curInfoModel.Claimed)
            {
                return;
            }
            _container.StartBackFlipAnimation(BackFlipAnimationEnded);
        }

        // PORTED_RVA: 0x5298694
        private void RerollAnimationEnded()
        {
            _modelView.CallRerollAnimationEnded();
        }

        // PORTED_RVA: 0x52986dc
        private void BackFlipAnimationEnded()
        {
            _modelView.CallShuffleAnimationEnded();
        }

        // PORTED_RVA: 0x5298724
        public void AnimateClaimedBackFlip()
        {
            _container.StopAllCoroutines();
            _container.StartBackFlipAnimation(() => _container.SetClaimedState(_curInfoModel.Claimed));
        }

        // PORTED_RVA: 0x52987d0
        public void AnimateClaimReward(Action<BirthdayDialogCard> animationEndedCallback)
        {
            _claimAnimationEndedCallback = animationEndedCallback;
            _container.StartClaimAnimation(OnClaimAnimationEnded);
        }

        // PORTED_RVA: 0x52988a0
        public void AnimateLastClaim(Action<BirthdayDialogCard> animationEndedCallback)
        {
            _claimAnimationEndedCallback = animationEndedCallback;
            _container.ClaimLastCardAnimation(OnClaimAnimationEnded);
        }

        // PORTED_RVA: 0x5298970
        private void OnClaimAnimationEnded()
        {
            _claimAnimationEndedCallback?.Invoke(this);
        }

        // PORTED_RVA: 0x5298990
        private void OnOpenButtonClicked()
        {
            if (_curInfoModel == null)
            {
                return;
            }

            if (_models.Values.Count(m => m.Claimed) >= _models.Count - 1)
            {
                if (!_curInfoModel.Claimed)
                {
                    _modelView.CallItemClicked(this);
                }
                else
                {
                    _container.StopClaimAnimation();
                }
            }
            else
            {
                _container.StartShuffleAnimation(OnFirstStageAnimationEnded);
            }
        }

        // PORTED_RVA: 0x5298df4
        private void OnCardClicked()
        {
            _modelView.CallItemClicked(this);
        }

        // PORTED_RVA: 0x5298e24
        private void OnItemsReset()
        {
            _container.ResetItemAnimation(RerollAnimationEnded, HalfRerollAnimationPlayed);
        }

        // PORTED_RVA: 0x5298ee4
        private void OnFirstStageAnimationEnded()
        {
            _modelView.CallFirstStageAnimationEnded();
        }

        // PORTED_RVA: 0x5298f2c
        public void SetupModel(IRewardInfoModel infoModel, bool isAnimated = true)
        {
            _curInfoModel = infoModel;
            if (isAnimated)
            {
                _container.SetClaimedState(infoModel.Claimed);
            }
            _container.RewardCell.Dispose();
            _container.GlowReward.Dispose();
            _container.RewardCell.Init(_manager, infoModel.RewardInfo);
            _container.GlowReward.Init(_manager, infoModel.RewardInfo);
            _container.RewardCell.Draw();
            _container.GlowReward.Draw();
        }

        // PORTED_RVA: 0x5299214
        protected override void OnDeactivate()
        {
            _container.CardButton.onClick.RemoveListener(OnCardClicked);
            _modelView.OpenButtonClicked -= OnOpenButtonClicked;
            _modelView.RerollButtonClicked -= OnRerollButtonClicked;
            _modelView.OnItemClicked -= OnCardSelected;
            _modelView.TimerReset -= OnItemsReset;
            _modelView.ItemsReset -= OnItemsReset;
            _container.RewardCell.Dispose();
            _container.GlowReward.Dispose();
        }
    }
}
