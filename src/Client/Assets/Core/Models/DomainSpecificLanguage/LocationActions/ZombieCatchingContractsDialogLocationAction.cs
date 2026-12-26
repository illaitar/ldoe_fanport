// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ZombieCatchingContractsDialogLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ZombieCatchingContractsDialogLocationAction : OverlayDialogLocationActionBase<OverlayDialogLocationActionDescription, ZombieCatchingContractsDialog>
    {
        // PORTED_RVA: 0x45cff2c
        public ZombieCatchingContractsDialogLocationAction(
            OverlayDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Dialog = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ZombieCatchingContractsDialog>("zombie_catching_contracts_dialog");
        }

        // PORTED_RVA: 0x45d0008
        protected override void SetupDialog()
        {
        }
    }
}
