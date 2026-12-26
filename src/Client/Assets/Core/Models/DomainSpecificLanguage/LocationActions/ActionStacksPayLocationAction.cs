// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ActionStacksPayLocationAction
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Client.Helpers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ActionStacksPayLocationAction : LocationActionBase<ActionStacksPayLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private readonly IActionDescription _action;
        private bool _payedByAds;
        private bool _buyShopPackMode;

        // PORTED_RVA: 0x45176e4
        public CharacterModel Character { get; }

        // PORTED_RVA: 0x45176ec
        public ILocationObject Target { get; }

        public bool Result
        {
            // PORTED_RVA: 0x45176f4
            get;
            // PORTED_RVA: 0x45176fc
            private set;
        }

        // PORTED_RVA: 0x4517734
        public ActionStacksPayLocationAction(
            ActionStacksPayLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = target;
            _context = context;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _auto = Character.States["auto"];
            _action = _context.References.Actions[description.ActionId];
        }

        // PORTED_RVA: 0x45179a0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45179a4
        protected override void OnStart()
        {
            Vector3 direction = (Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector());

            ActionStacksPayDialogController dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            if (dialog.IsShow || dialog.IsAnimate)
            {
                Complete();
                return;
            }

            ActionStacksPayLocationActionAnalyticsHelper.TrySendConfiguredAnalyticsOnOpen(Description, _context, Target, _action.Price);

            _buyShopPackMode = !string.IsNullOrEmpty(Description.ShopPackId)
                && !_action.Price.Check(_context.Player)
                && OfferHelper.ThereIsAvailableShopPack(_context.References, _context.Player, _context.StandardArguments, Description.ShopPackId);

            if (!_buyShopPackMode)
            {
                dialog.Setup(Character, _action, Description.ContentViewId, true, false, _context.LocationModel.Id);
            }
            else
            {
                dialog.Setup(Character, _action.Price, Description.ContentViewId, "ui_buy_button", true, true, true);
            }

            _payedByAds = false;
            dialog.AddOnConfirm(result =>
            {
                _payedByAds = result && dialog.IsConfirmedByAds;
                Result = result;
                Complete();
            });
            dialog.Show();

            _cancelled.Changed += OnCancel;
            _auto.Changed += OnAutoChanged;
            Character.States.Deactivate("player_stealth");
            Character.States.Activate("busy");
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x451860c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4518610
        private void OnConfirmClick(bool result)
        {
            Result = result;
            Complete();
        }

        // PORTED_RVA: 0x451866c
        private void MakeAction(bool result)
        {
            if (!result)
            {
                return;
            }

            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddObject("location_object", Target);

            if (_payedByAds)
            {
                _action.Reward.Award(_context.Player, arguments);
                ActionStacksPayLocationActionAnalyticsHelper.TrySendConfiguredAnalytics(Description, _context, Target, _action.Price);
            }
            else if (_action.Check(_context.Player, arguments))
            {
                _action.Make(_context.Player, arguments);
                ActionStacksPayLocationActionAnalyticsHelper.TrySendConfiguredAnalytics(Description, _context, Target, _action.Price);
            }
            else if (_buyShopPackMode)
            {
                _context.ManagerModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop")?.OpenShopPackDialog(Description.ShopPackId);
            }
        }

        // PORTED_RVA: 0x4518d4c
        private void OnAutoChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4518d94
        private void OnCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4518ddc
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
            Character.States.Deactivate("busy");
            _cancelled.Changed -= OnCancel;
            _auto.Changed -= OnAutoChanged;
            _context.ManagerModelView.DialogsModel.OverlayDialogs.Hide("action_stacks_pay");
            MakeAction(Result);
        }

        // PORTED_RVA: 0x4519100
        protected override void Disposed()
        {
        }
    }
}
