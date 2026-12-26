// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ZombieExplorationContractsDialogLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ZombieExplorationContractsDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescription, ZombieExplorationContractsDialog>
    {
        // PORTED_RVA: 0x45d000c
        public ZombieExplorationContractsDialogLocationAction(
            OverlayDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ZombieExplorationContractsDialog>("zombie_exploration_contracts_dialog");
        }

        // PORTED_RVA: 0x45d00e8
        protected override void SetupDialog()
        {
        }
    }
}
