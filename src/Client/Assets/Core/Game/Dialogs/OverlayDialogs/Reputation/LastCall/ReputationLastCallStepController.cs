// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.ReputationLastCallStepController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall
{
    public sealed class ReputationLastCallStepController : BaseCoreController, IReputationStepController
    {
        private readonly GameManager _manager;
        private readonly ReputationLastCallDialogContainer _container;
        private readonly ReputationLastCallStepDescription _description;
        private readonly ReputationModel _model;
        private readonly IEnumerable<SingleRewardInfo> _rewardInfos;
        private IPayment _payment;
        private IList<RewardCell> _rewardCells;

        // PORTED_RVA: 0x4f65e6c
        // PORTED_RVA: 0x4f65f1c
        public event Action<bool> Completed;

        // PORTED_RVA: 0x4f657e0
        public ReputationLastCallStepController(
            GameManager manager,
            ReputationLastCallDialogContainer container,
            ReputationLastCallStepDescription description,
            ReputationModel model,
            IEnumerable<SingleRewardInfo> rewardInfos)
        {
            _manager = manager;
            _container = container;
            _description = description;
            _model = model;
            _rewardInfos = rewardInfos;
        }

        // PORTED_RVA: 0x4f65fcc
        protected override void OnActivate()
        {
            InitPrice();
            InitView();
            Attach();
        }

        // PORTED_RVA: 0x4f66470
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(OnCloseButtonClicked);
            _container.GetRewardsBuyButton.onClick.AddListener(OnGetRewardsBuyButtonClicked);
        }

        // PORTED_RVA: 0x4f66568
        private async void OnCloseButtonClicked()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "name", _description.CloseDialogTitleTerm },
                { "description", _description.CloseDialogDescriptionTerm },
                { "button_label", _description.CloseDialogButtonLabelTerm },
                { "confirm_button_state", 0 },
                { "buttons_state", 0 }
            };
            dialog.SetupParams(dialogParams);
            dialog.Show();
            if (await dialog.WaitAnswer())
            {
                CallCompleted(false);
            }
        }

        // PORTED_RVA: 0x4f66610
        private async void OnGetRewardsBuyButtonClicked()
        {
            if (!_payment.CheckPrice(_manager.Player))
            {
                ShopUtility.ShowBuyCoinsDialog(_manager, _payment.PriceAmount);
                return;
            }

            IdNamePaymentSessionData sessionData = new IdNamePaymentSessionData(_payment.PaymentDescriptionId, "season_complete_offer_title");
            bool result = await _payment.PayAsync(null, sessionData, _manager.Player);
            CallCompleted(result);
        }

        // PORTED_RVA: 0x4f65fec
        private async void InitPrice()
        {
            _payment = FactoryManager.Factory.Build<IPayment>(_description.Payment.Type, _manager, _description.Payment);
            _payment.Init();
            _container.SetGetRewardsBuyButtonPrice(new Left<Unit, string>(Unit.unit));
            await _payment.WaitForPriceAsync();
            _container.SetGetRewardsBuyButtonPrice(
                _payment.Check()
                    ? (IEither<Unit, string>)new Right<Unit, string>(_payment.FormatPrice())
                    : new Left<Unit, string>(Unit.unit));
        }

        // PORTED_RVA: 0x4f66094
        private void InitView()
        {
            _container.SetTitle(
                _description.TitleTerm,
                _description.DescriptionTerm,
                _manager.LoadManager.GetSprite(_description.BackgroundIcon));
            _container.SetGetRewardsButton(
                GetRewardsButtonState.Buy,
                _description.GetRewardsButtonLabelTerm,
                _description.GetRewardsButtonCaptionTerm);
            _container.SetVipPoints((int)_description.VipPointsAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            _container.SetReputationLevel((_description.ReputationLevelTerm, _model.ReputationLevelResource.AvailableLevelIndex + 1));
            _rewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(
                _manager,
                _rewardInfos,
                _container.RewardsRoot,
                new Left<string, GameObject>("prefab/LastCallItemCell"));
            _container.SetRewardsCount(_description.RewardsCountTerm, _rewardCells.Count);
        }

        // PORTED_RVA: 0x4f666b8
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClicked);
            _container.GetRewardsBuyButton.onClick.RemoveListener(OnGetRewardsBuyButtonClicked);
        }

        // PORTED_RVA: 0x4f667b0
        private void CallCompleted(bool rewardsWasTaken)
        {
            Completed?.Invoke(rewardsWasTaken);
        }

        // PORTED_RVA: 0x4f667d0
        protected override void OnDeactivate()
        {
            Detach();
            foreach (RewardCell rewardCell in _rewardCells)
            {
                rewardCell.Dispose();
                UnityEngine.Object.Destroy(rewardCell.gameObject);
            }

            _rewardCells.Clear();
        }
    }
}
