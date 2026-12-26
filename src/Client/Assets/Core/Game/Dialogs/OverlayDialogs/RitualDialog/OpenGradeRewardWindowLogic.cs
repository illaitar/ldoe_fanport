// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.OpenGradeRewardWindowLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class OpenGradeRewardWindowLogic : IRitualGetRewardLogic
    {
        private readonly RitualStagesViewController _viewController;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4f39ba8
        public OpenGradeRewardWindowLogic(GameManager manager, RitualDialogController dialogController)
        {
            _viewController = dialogController.ViewController;
            _manager = manager;
        }

        // PORTED_RVA: 0x4f39bf4
        public void PressedGetReward()
        {
            RitualStageDescription stage = _viewController.ViewDescription.RitualStages[_viewController.GetCurrentCompletedStageIndex()];
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "default_bottom_rewards", _viewController.GetCurrentReceivedRewards() },
                { "default_top_rewards", new List<IReward>(2) { stage.ExperienceReward, stage.SecondResourceReward } },
                { "grade_bottom_rewards", _viewController.GetCurrentGradeRewards() },
                { "grade_top_rewards", new List<IReward>(2) { stage.ExperienceGradeReward, stage.SecondResourceGradeReward } },
                { "complete_dialog_action", (Action)(() => OnRewardsAwarded(_viewController)) },
                { "content_id", _viewController.ViewDescription.GradeRewardDialogContentId }
            };

            _manager.ModelView.DialogsModel.HideAllOverlayDialogs();
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("grade_reward_dialog", args));
        }

        // PORTED_RVA: 0x4f3a644
        private static void OnRewardsAwarded(RitualStagesViewController viewController)
        {
            viewController.ResetDataToCompletedState();
        }
    }
}
