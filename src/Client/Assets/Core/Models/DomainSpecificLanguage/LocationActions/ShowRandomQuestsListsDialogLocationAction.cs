// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowRandomQuestsListsDialogLocationAction
using Assets.Core.Game.Dialogs.OverlayDialogs.Quests;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowRandomQuestsListsDialogLocationAction : LocationActionBase<ShowGiftDialogLocationActionDescription>
    {
        private BattleContext _context;
        private ShowGiftDialogLocationActionDescription _description;

        // PORTED_RVA: 0x459de18
        public ShowRandomQuestsListsDialogLocationAction(ShowGiftDialogLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
            _context = context;
        }

        // PORTED_RVA: 0x459deb0
        protected override void OnInit()
        {
            RandomQuestsListDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<RandomQuestsListDialog>("random_quests_list");
            dialog.Show();
            dialog.Setup(_description.Content);
        }

        // PORTED_RVA: 0x459df58
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x459df5c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459df60
        protected override void Disposed()
        {
        }
    }
}
