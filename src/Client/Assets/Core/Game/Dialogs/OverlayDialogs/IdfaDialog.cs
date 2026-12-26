// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.IdfaDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class IdfaDialog : YesNowNotifyDialog
    {
        private IReward _showReward;
        private IReward _conformReward;
        private IReward _cancelReward;

        // PORTED_RVA: 0x4f12488
        protected override void OnInit()
        {
            base.OnInit();
            EmptyReward emptyReward = new EmptyReward(new Dictionary<string, object> { { "type", "empty" } });
            _showReward = emptyReward;
            _conformReward = emptyReward;
            _cancelReward = emptyReward;
        }

        // PORTED_RVA: 0x4f12684
        private void InitRewards()
        {
            IDictionary<string, object> paramsNode = _manager.References.ContentViews["idfa_dialog"].ParamsNode;
            string showRewardId = paramsNode.GetString("show_dialog_reward", string.Empty);
            string confirmRewardId = paramsNode.GetString("conform_dialog_reward", string.Empty);
            string cancelRewardId = paramsNode.GetString("cancel_dialog_reward", string.Empty);
            _showReward = _manager.References.Rewards[showRewardId].Reward;
            _conformReward = _manager.References.Rewards[confirmRewardId].Reward;
            _cancelReward = _manager.References.Rewards[cancelRewardId].Reward;
        }

        // PORTED_RVA: 0x4f129ac
        protected override void OnShow()
        {
            base.OnShow();
            InitRewards();
            _showReward.Award(_manager.Player);
        }

        // PORTED_RVA: 0x4f12a80
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            _manager.Player.Context.ModelView.IdfaModel.Show();
            _conformReward.Award(_manager.Player);
        }

        // PORTED_RVA: 0x4f12bbc
        protected override void OnCancelClick()
        {
            base.OnCancelClick();
            _cancelReward.Award(_manager.Player);
        }
    }
}
