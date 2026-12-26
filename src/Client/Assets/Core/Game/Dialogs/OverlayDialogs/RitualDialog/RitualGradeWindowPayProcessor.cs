// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualGradeWindowPayProcessor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    internal sealed class RitualGradeWindowPayProcessor : IPayProcessor
    {
        private readonly Action _completeDialogAction;
        private readonly GradeRewardDialogContainer _container;
        private readonly IList<IReward> _defaultBottomRewards;
        private readonly IList<IReward> _gradeBottomRewards;
        private readonly IList<IReward> _defaultTopRewards;
        private readonly IList<IReward> _gradeTopRewards;
        private readonly string _contentId;
        private readonly GradeRewardDialogDescription _description;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4f3841c
        public RitualGradeWindowPayProcessor(
            GameManager manager,
            GradeRewardDialogDescription description,
            GradeRewardDialogContainer container,
            Action completeDialogAction,
            IList<IReward> defaultBottomRewards,
            IList<IReward> defaultTopRewards,
            IList<IReward> gradeBottomRewards,
            IList<IReward> gradeTopRewards,
            string contentId)
        {
            _manager = manager;
            _container = container;
            _description = description;
            _defaultBottomRewards = defaultBottomRewards;
            _defaultTopRewards = defaultTopRewards;
            _gradeBottomRewards = gradeBottomRewards;
            _gradeTopRewards = gradeTopRewards;
            _completeDialogAction = completeDialogAction;
            _contentId = contentId;
        }

        // PORTED_RVA: 0x4f3f1a0
        public void ProceedFreeAward(Action completePayAction)
        {
            if (_description.PriceAction.CheckRequirement(_manager.Player, GetArgs(_defaultBottomRewards))
                && _description.ClientAction.Requirement.Check(_manager.Player, GetArgs(_defaultBottomRewards)))
            {
                _description.ClaimFreeRewardsReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                ProceedComplete(completePayAction, _defaultBottomRewards.Union(_defaultTopRewards), false);
            }
            else
            {
                _container.FreeNotifyController.Show(LocalizationManager.GetTermTranslation(_description.InventoryFullTerm));
            }
        }

        // PORTED_RVA: 0x4f3f9c4
        public void ProceedServerPay(Action completePayAction, Action hideDialogAction)
        {
            if (!_description.PriceAction.CheckPrice(_manager.Player))
            {
                hideDialogAction?.Invoke();
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    ["category"] = _description.NotEnoughResourceShopCategory,
                    ["action"] = (Action)(() => OnShopHide(_manager, _defaultBottomRewards, _defaultTopRewards, _gradeBottomRewards, _gradeTopRewards, _completeDialogAction, _contentId))
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", parameters);
                return;
            }

            ProceedServerGradeAward(completePayAction);
        }

        // PORTED_RVA: 0x4f3fc00
        private void ProceedServerGradeAward(Action completePayAction)
        {
            if (!_description.PriceAction.CheckRequirement(_manager.Player, GetArgs(_gradeBottomRewards)))
            {
                _container.GradeNotifyController.Show(LocalizationManager.GetTermTranslation(_description.InventoryFullTerm));
                return;
            }

            _description.PriceAction.Make(
                _description.SyncAnalytics,
                _manager.Player,
                () => OnExecuteServerPay(completePayAction, _gradeBottomRewards.Union(_gradeTopRewards)),
                OnFailExecuteServerPay);
        }

        // PORTED_RVA: 0x4f3fef4
        private void OnExecuteServerPay(Action completePayAction, IEnumerable<IReward> rewards)
        {
            ProceedComplete(completePayAction, rewards);
        }

        // PORTED_RVA: 0x4f3fefc
        private void OnFailExecuteServerPay()
        {
        }

        // PORTED_RVA: 0x4f3ff00
        public void ProceedClientPay(Action completePayAction)
        {
            if (!_description.ClientAction.Price.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _container.GradeNotifyController.Show(LocalizationManager.GetTermTranslation(_description.NotEnoughSingleResourceTerm));
                return;
            }

            ProceedClientGradeAward(completePayAction);
        }

        // PORTED_RVA: 0x4f40118
        private void ProceedClientGradeAward(Action completePayAction)
        {
            if (!_description.ClientAction.Requirement.Check(_manager.Player, GetArgs(_gradeBottomRewards)))
            {
                _container.GradeNotifyController.Show(LocalizationManager.GetTermTranslation(_description.InventoryFullTerm));
                return;
            }

            _description.ClientAction.Make(_manager.Player, _manager.EntityContext.Arguments);
            ProceedComplete(completePayAction, _gradeBottomRewards.Union(_gradeTopRewards));
        }

        // PORTED_RVA: 0x4f3f600
        private void ProceedComplete(Action completePayCallback, IEnumerable<IReward> rewards, bool isGrade = true)
        {
            foreach (IReward reward in rewards)
            {
                reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            completePayCallback?.Invoke();
            if (isGrade && _description.IsSendGradeRewardToInbox)
            {
                ShowSendToInboxPanel();
            }
        }

        // PORTED_RVA: 0x4f403f4
        private void ShowSendToInboxPanel()
        {
            if (!_manager.References.ContentViews.TryGetValue(_description.SendToInboxNotifyWindowId, out ContentView contentView))
            {
                return;
            }

            ShowMessageNotifyDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            dialog.SetText(
                LocalizationManager.GetTermTranslation(contentView.Name),
                LocalizationManager.GetTermTranslation(contentView.Description));
            dialog.Show();
        }

        // PORTED_RVA: 0x4f3f534
        private Arguments GetArgs(IEnumerable<IReward> rewards)
        {
            Arguments arguments = new Arguments(_manager.EntityContext.Arguments);
            arguments.AddObject("inventory_stacks", RewardInfoCalculator.GetRewardStacks(_manager, rewards));
            return arguments;
        }

        // PORTED_RVA: 0x4f40584
        private static void OnShopHide(
            GameManager manager,
            IList<IReward> defaultBottomRewards,
            IList<IReward> defaultTopRewards,
            IList<IReward> gradeBottomRewards,
            IList<IReward> gradeTopRewards,
            Action completeDialogAction,
            string contentId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "default_bottom_rewards", defaultBottomRewards },
                { "default_top_rewards", defaultTopRewards },
                { "grade_bottom_rewards", gradeBottomRewards },
                { "grade_top_rewards", gradeTopRewards },
                { "content_id", contentId },
                { "complete_dialog_action", completeDialogAction }
            };
            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("grade_reward_dialog", args));
        }
    }
}
