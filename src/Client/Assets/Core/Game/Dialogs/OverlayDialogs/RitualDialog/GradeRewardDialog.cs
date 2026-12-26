// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.GradeRewardDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Midseasons.CellsControllers;
using Assets.Core.Game.Shop.PriceInfo;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class GradeRewardDialog : ModalDialogController
    {
        [SerializeField]
        private GradeRewardDialogContainer _container;

        private IList<IReward> _defaultBottomRewards;
        private IList<IReward> _gradeBottomRewards;
        private IList<IReward> _defaultTopRewards;
        private IList<IReward> _gradeTopRewards;
        private string _contentId;
        private GradeRewardDialogDescription _description;
        private Action _completeDialogAction;
        private IPayProcessor _payProcessor;

        // PORTED_RVA: 0x4f378dc
        protected override void OnShow()
        {
            base.OnShow();
            _defaultBottomRewards = GetParam<IList<IReward>>("default_bottom_rewards");
            _gradeBottomRewards = GetParam<IList<IReward>>("grade_bottom_rewards");
            _defaultTopRewards = GetParam<IList<IReward>>("default_top_rewards");
            _gradeTopRewards = GetParam<IList<IReward>>("grade_top_rewards");
            _contentId = GetParam<string>("content_id");
            _completeDialogAction = GetParam<Action>("complete_dialog_action");

            _description = new GradeRewardDialogDescription(_manager, _manager.References.ContentViews[_contentId].ParamsNode);
            _payProcessor = new RitualGradeWindowPayProcessor(
                _manager,
                _description,
                _container,
                _completeDialogAction,
                _defaultBottomRewards,
                _defaultTopRewards,
                _gradeBottomRewards,
                _gradeTopRewards,
                _contentId);

            _container.TopRewardsState.State = _defaultTopRewards[1].Type != "empty" ? 1 : 0;
            _container.LocalizeDescription.Term = _description.DescriptionTerm;
            double amount = _description.PriceAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _container.PriceAmountText.text = string.Format("{0}", (int)Math.Round(amount));

            SetResourceIcon();
            DrawRewards(_defaultBottomRewards, _container.BottomDefaultRewardCells);
            DrawRewards(_gradeBottomRewards, _container.BottomGradeRewardCells);
            DrawRewards(_defaultTopRewards, _container.TopDefaultRewardCells);
            DrawRewards(_gradeTopRewards, _container.TopGradeRewardCells);
            Attach();
        }

        // PORTED_RVA: 0x4f3907c
        private void OnGetFreeRewardClicked()
        {
            _payProcessor.ProceedFreeAward(PayCompleted);
        }

        // PORTED_RVA: 0x4f39170
        private void OnGetGradeRewardClicked()
        {
            if (_description.IsSingleResource)
            {
                _payProcessor.ProceedClientPay(PayCompleted);
            }
            else
            {
                _payProcessor.ProceedServerPay(PayCompleted, Hide);
            }
        }

        // PORTED_RVA: 0x4f39310
        private void PayCompleted()
        {
            Hide();
            _completeDialogAction?.Invoke();
        }

        // PORTED_RVA: 0x4f38924
        private void DrawRewards(IEnumerable<IReward> rewards, IList<SimpleCellRewardController> cells)
        {
            int index = 0;
            foreach (IReward reward in rewards)
            {
                if (index >= cells.Count)
                {
                    break;
                }

                DialogViewItemsHelper.SetViewForReward(_manager, reward.GetInfo(_manager), reward.ViewId, cells[index]);
                index++;
            }

            while (index < cells.Count)
            {
                cells[index].Dispose();
                cells[index].Init(_manager, "empty", Array.Empty<object>());
                index++;
            }
        }

        // PORTED_RVA: 0x4f38508
        private void SetResourceIcon()
        {
            string spriteId = _description.IsSingleResource
                ? FactoryManager.Factory.Build<IPriceInfo>(_description.ClientAction.Price.Type, _manager, _description.ClientAction.Price).SpriteId
                : _description.PriceAction.GetResourceIcon(_manager.References);
            _container.ResourcePriceIcon.sprite = _manager.LoadManager.GetSprite(spriteId);
        }

        // PORTED_RVA: 0x4f3934c
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f39488
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f39368
        private void InnerDispose()
        {
            if (_container == null)
            {
                return;
            }

            if (_container.FreeNotifyController != null)
            {
                _container.FreeNotifyController.Dispose();
            }

            if (_container.GradeNotifyController != null)
            {
                _container.GradeNotifyController.Dispose();
            }

            _container.DisposeViewItems();
            Detach();
        }

        // PORTED_RVA: 0x4f38f84
        private void Attach()
        {
            _container.GetFreeRewardButton.onClick.AddListener(OnGetFreeRewardClicked);
            _container.GetGradableRewardButton.onClick.AddListener(OnGetGradeRewardClicked);
        }

        // PORTED_RVA: 0x4f39944
        private void Detach()
        {
            _container.GetFreeRewardButton.onClick.RemoveListener(OnGetFreeRewardClicked);
            _container.GetGradableRewardButton.onClick.RemoveListener(OnGetGradeRewardClicked);
        }

        // PORTED_RVA: 0x4f39a3c
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f39a4c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f39ae0
        public GradeRewardDialog()
        {
        }
    }
}
