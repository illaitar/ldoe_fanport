// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class ActController : ExpandingActsItemControllerBase<IActDescription>
    {
        private readonly ActContainer _actContainer;
        private readonly ActsPanelModel _model;

        // PORTED_RVA: 0x52d5940
        // PORTED_RVA: 0x52d59f4
        public event Action<IActDescription> ActOpened;

        // PORTED_RVA: 0x52d5aa8
        public ActController(
            ExpandingActsItemContainer container,
            GameManager manager,
            IActDescription description,
            Selection<IActDescription> selection)
            : base(container, manager, description, selection)
        {
            _actContainer = (ActContainer)_container;
            _model = _manager.Player.ActsAndBunkers.ActModel;
        }

        // PORTED_RVA: 0x52d5bdc
        private void OnOpenButtonClicked()
        {
            ActOpened?.Invoke(_description);
        }

        // PORTED_RVA: 0x52d5bfc
        private void OnPremiumButtonClicked()
        {
            ActsBuyPremiumDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ActsBuyPremiumDialog>("acts_buy_premium_dialog");
            dialog.Setup(_description, OnPaymentSucceed);
            dialog.Show();
            _manager.AnalyticsManager.CustomTrack(true, true, "acts", "premium", "open");
        }

        // PORTED_RVA: 0x52d5d84
        protected override void OnShow()
        {
            _actContainer.SetImage(_manager.LoadManager.GetSprite(_description.Image));
            _actContainer.SetTerms(_description.TitleTerm, _description.LongTitleTerm, _description.DescriptionTerm);
            _actContainer.SetLockedTerms(
                _description.TitleTerm,
                _description.LongTitleTerm,
                _description.GetLockedDescriptionText(_manager.Player, _manager.EntityContext.Arguments));
            _actContainer.SetCloseTerms(_description.TitleTerm, _description.LongTitleTerm, _description.DescriptionTerm);
            _actContainer.SetPremiumState(_description.PremiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments));
            _actContainer.SetActivePremiumButton(_description.PremiumButtonRequirement.Check(_manager.Player));
            _actContainer.RewardsNotify.DrawAvailableRewardsCount(_model.GetAvailableRewardsCountForAct(_description));
        }

        // PORTED_RVA: 0x52d65dc
        protected override void DrawOpenItem()
        {
            int count = Math.Min(_description.PreviewActRewards.Count, _actContainer.RewardCells.Count);
            for (int i = 0; i < count; i++)
            {
                _actContainer.RewardCells[i].Draw(_manager, _description.PreviewActRewards[i], _description.PremiumUnlockRequirement);
            }

            for (int i = count; i < _actContainer.RewardCells.Count; i++)
            {
                _actContainer.RewardCells[i].Hide();
            }

            _actContainer.OpenButton.interactable = true;
            _actContainer.SetActivePremiumButton(_description.PremiumButtonRequirement.Check(_manager.Player));
            _actContainer.SetImageState(0);
        }

        // PORTED_RVA: 0x52d6d2c
        private void UpdateRewardsState()
        {
            int count = Math.Min(_description.PreviewActRewards.Count, _actContainer.RewardCells.Count);
            for (int i = 0; i < count; i++)
            {
                _actContainer.RewardCells[i].UpdateCalcState();
            }

            _actContainer.RewardsNotify.DrawAvailableRewardsCount(_model.GetAvailableRewardsCountForAct(_description));
        }

        // PORTED_RVA: 0x52d6f10
        protected override void DrawLockItem()
        {
            _actContainer.SetImageState(1);
        }

        // PORTED_RVA: 0x52d6f3c
        protected override void DrawCloseItem()
        {
            _actContainer.SetCompleteState(_description.CompleteRequirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? 1 : 0);
            _actContainer.SetImageState(0);
            _actContainer.OpenButton.interactable = false;
            _actContainer.SetActivePremiumButton(false);
        }

        // PORTED_RVA: 0x52d7110
        private void OnPaymentSucceed()
        {
            if (_actContainer != null && _description != null)
            {
                _actContainer.SetPremiumState(_description.PremiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments));
                _actContainer.SetActivePremiumButton(_description.PremiumButtonRequirement.Check(_manager.Player));
                UpdateRewardsState();
                _model.CallPremiumUnlocked();
            }
        }

        // PORTED_RVA: 0x52d73e8
        private void OnPremiumUnlocked()
        {
            _actContainer.RewardsNotify.DrawAvailableRewardsCount(_model.GetAvailableRewardsCountForAct(_description));
        }

        // PORTED_RVA: 0x52d744c
        protected override void OnAttach()
        {
            _actContainer.OpenButton.onClick.AddListener(OnOpenButtonClicked);
            _actContainer.PremiumButton.onClick.AddListener(OnPremiumButtonClicked);
            _model.PremiumUnlocked += OnPremiumUnlocked;
        }

        // PORTED_RVA: 0x52d75a0
        protected override void OnDetach()
        {
            if (_actContainer != null)
            {
                _actContainer.OpenButton.onClick.RemoveListener(OnOpenButtonClicked);
                _actContainer.PremiumButton.onClick.RemoveListener(OnPremiumButtonClicked);
            }

            _model.PremiumUnlocked -= OnPremiumUnlocked;
        }

        // PORTED_RVA: 0x52d7760
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            foreach (ActRewardCell cell in _actContainer.RewardCells)
            {
                cell.Dispose();
            }
        }
    }
}
