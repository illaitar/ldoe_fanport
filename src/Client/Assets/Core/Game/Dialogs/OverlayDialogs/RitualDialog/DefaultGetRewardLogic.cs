// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.DefaultGetRewardLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class DefaultGetRewardLogic : IRitualGetRewardLogic
    {
        private readonly RitualDialogViewDescription _viewDescription;
        private readonly RitualStagesViewController _viewController;
        private readonly RitualDialogController _controller;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4f36724
        public DefaultGetRewardLogic(GameManager manager, RitualDialogController controller)
        {
            _controller = controller;
            _viewController = _controller.ViewController;
            _viewDescription = _controller.ViewDescription;
            _manager = manager;
        }

        // PORTED_RVA: 0x4f367ac
        public void PressedGetReward()
        {
            RitualStageDescription stage = _viewDescription.RitualStages[_viewController.GetCurrentCompletedStageIndex()];
            if (!stage.TakeButtonAction.Check(_manager.Player, RitualDialogController.GetArgs(_manager, RewardInfoCalculator.GetRewardStacks(_manager, _viewController.GetCurrentReceivedRewards()))))
            {
                _controller.Container.LeftStageContainer.FullInventoryLabelNotifyController.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
                return;
            }

            _viewController.ProceedCompleted(stage.TakeButtonAction);
            _controller.RegenerateDialog();
        }
    }
}
