// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowGiftDialogLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowGiftDialogLocationAction : LocationActionBase<ShowGiftDialogLocationActionDescription>
    {
        private BattleContext _context;
        private ShowGiftDialogLocationActionDescription _description;
        private IActionDescription _actionDescription;
        private readonly IServerCommandModel _commandModel;

        // PORTED_RVA: 0x459d354
        public ShowGiftDialogLocationAction(
            ShowGiftDialogLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
            _context = context;
            _commandModel = _context.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x459d414
        protected override void OnInit()
        {
            _actionDescription = _context.References.Actions[_description.Action];
            if (!_actionDescription.Check(_context.Player))
            {
                return;
            }

            if (string.IsNullOrEmpty(_description.SyncRule))
            {
                AwardClientRewards();
                return;
            }

            if (_commandModel.IsEmpty)
            {
                ExtendedCustomRuleResourceCommand command = new ExtendedCustomRuleResourceCommand(_context.Player, _description.SyncRule, _description.Action);
                Attach();
                _commandModel.AddAction(command);
            }
        }

        // PORTED_RVA: 0x459d8f4
        private void OnExecuted()
        {
            Detach();
            AwardClientRewards();
            Complete();
        }

        // PORTED_RVA: 0x459dae0
        private void OnFailExecute()
        {
            Detach();
            Complete();
        }

        // PORTED_RVA: 0x459d848
        private void AwardClientRewards()
        {
            GoToShopDialog dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<GoToShopDialog>("go_to_shop_gift_weapon");
            dialog.SetContent(_description.Content);
            dialog.Show();
        }

        // PORTED_RVA: 0x459db30
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x459db34
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459d6b4
        private void Attach()
        {
            _commandModel.OnExecuted += OnExecuted;
            _commandModel.OnFailExecuted += OnFailExecute;
        }

        // PORTED_RVA: 0x459d94c
        private void Detach()
        {
            _commandModel.OnExecuted -= OnExecuted;
            _commandModel.OnFailExecuted -= OnFailExecute;
        }

        // PORTED_RVA: 0x459db38
        protected override void Disposed()
        {
            Detach();
        }
    }
}
