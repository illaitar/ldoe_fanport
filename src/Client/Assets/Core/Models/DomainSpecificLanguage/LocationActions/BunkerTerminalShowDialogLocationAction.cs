// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerTerminalShowDialogLocationAction
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerTerminalShowDialogLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private CharacterModel _character;
        private ILocationObject _target;
        private readonly string _triggerId;
        private const string IdDialog = "bunker_object";

        // PORTED_RVA: 0x452ef00
        public BunkerTerminalShowDialogLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
            _target = target;
            _triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
        }

        // PORTED_RVA: 0x452f054
        protected override void OnInit()
        {
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "trigger_id", _triggerId }
            };
            Context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams(IdDialog, data));
            Context.ManagerModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnDialogHide);
        }

        // PORTED_RVA: 0x452f5fc
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x452f600
        private void OnDialogHide(string dialogId)
        {
            if (dialogId == IdDialog)
            {
                Context.ManagerModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnDialogHide);
                Complete();
            }
        }

        // PORTED_RVA: 0x452f6cc
        protected override void Completed()
        {
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
            base.Completed();
        }

        // PORTED_RVA: 0x452f844
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452f848
        protected override void Disposed()
        {
        }
    }
}
