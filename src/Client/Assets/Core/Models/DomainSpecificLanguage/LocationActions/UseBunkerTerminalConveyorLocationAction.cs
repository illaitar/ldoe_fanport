// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseBunkerTerminalConveyorLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Terminal;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseBunkerTerminalConveyorLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private ILocationObject _target;
        private ILocationObject _owner;
        private string _trigger;
        private CharacterModel _character;

        // PORTED_RVA: 0x45bfe14
        public UseBunkerTerminalConveyorLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _character = (CharacterModel)_owner;
            _target = target;
        }

        // PORTED_RVA: 0x45bff08
        protected override void OnInit()
        {
            _trigger = _target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            SupplyTerminalDialog dialog = Context.ManagerModelView.DialogsModel.OverlayDialogs.Get<SupplyTerminalDialog>("supply_terminal");
            string resourceId = Context.References.ContentViews[_trigger].ParamsNode.GetString("resource_id", string.Empty);
            IActionDescription actionDescription = Context.References.Actions[_trigger];
            dialog.SetAmount((CharacterModel)_owner, actionDescription, resourceId);
            dialog.AddOnConfirm(OnOkClick);
            dialog.Show();
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45c0514
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45c0518
        private void OnOkClick(bool result)
        {
            if (result)
            {
                IActionDescription actionDescription = Context.References.Actions[_trigger];
                if (!actionDescription.Check(Context.Player))
                {
                    return;
                }
                actionDescription.Make(Context.Player);
                Context.LocationModel.SetTrigger(_trigger, true);
            }
            Complete();
        }

        // PORTED_RVA: 0x45c06ec
        public override void Update(double deltaTime)
        {
            if (!Context.ManagerModelView.DialogsModel.OverlayDialogs.IsShow("supply_terminal"))
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45c0794
        protected override void Disposed()
        {
        }
    }
}
