// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationQuestItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.QuestsNew;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public abstract class InvestigationQuestItem : InvestigationBoardItem
    {
        // PORTED_RVA: 0x4f81b94
        protected InvestigationQuestItem(InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
            : base(cardContainer, itemContainer)
        {
        }

        // PORTED_RVA: 0x4f81ec4
        protected void UpdateCardView(GameManager manager, InvestigationQuestViewDescription viewDescription, IQuestInfo questInfo)
        {
            _cardContainer.DescriptionText.text = LocalizationManager.GetTermTranslation(viewDescription.DescriptionTerm, true);
            _cardContainer.TaskText.text = LocalizationManager.GetTermTranslation(viewDescription.TaskTerm, true);
            int counter = questInfo.GetActiveTasksInfo().Any() ? questInfo.GetActiveTasksInfo().First().TaskCounter : 0;
            _cardContainer.TaskCountText.text = string.Format("{0} / {1}", counter, viewDescription.TaskCount);
            UpdateRewardView(manager, viewDescription);
        }

        // PORTED_RVA: 0x4f821f0
        protected void UpdateButtons(GameManager manager, IQuestInfo questInfo, InvestigationQuestViewDescription viewDescription)
        {
            _cardContainer.StartQuestButtonActiveState.State = questInfo.InProgress ? 1 : 0;
            _cardContainer.CancelQuestButtonActiveState.State = questInfo.InProgress ? viewDescription.CancelButtonActiveState : viewDescription.CancelButtonInactiveState;
            _cardContainer.GetRewardButtonActiveState.State = !questInfo.IsCompleted ? 1 : 0;
            _cardContainer.GetRewardButton.interactable = questInfo.IsCompleted;
            _cardContainer.CancelQuestButton.interactable = questInfo.InProgress;
            _cardContainer.StartQuestButton.interactable = !questInfo.InProgress && viewDescription.EnableRequirement.Check(manager.Player, GetArgs(manager));
        }

        // PORTED_RVA: 0x4f82d78
        protected bool CheckInventory(GameManager manager, RewardedInvestigationItemViewDescription viewDescription)
        {
            IActionDescription completeAction = manager.References.Actions[viewDescription.CompleteActionId];
            if (completeAction.Check(manager.Player, GetArgs(manager)))
            {
                return true;
            }

            _cardContainer.FullInventoryLabelNotifyController.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full", true));
            return false;
        }
    }
}
