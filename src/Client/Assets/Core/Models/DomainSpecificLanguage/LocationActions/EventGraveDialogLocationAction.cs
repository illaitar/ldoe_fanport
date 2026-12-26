// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EventGraveDialogLocationAction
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
    public class EventGraveDialogLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x45574c8
        public EventGraveDialogLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _owner = owner;
            _battleContext = context;
        }

        // PORTED_RVA: 0x4557570
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4557574
        protected override void OnStart()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value).normalized;
            Vector3 rotation = direction.RotationVector();
            _characterModel = (CharacterModel)_owner;
            _characterModel.SetRotation(rotation, true);
            if (_characterModel.States.ContainsKey("player_stealth"))
            {
                _characterModel.States.Deactivate("player_stealth");
            }
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("grave", new Dictionary<string, object>
            {
                { "grave", _target }
            }));
            Complete();
        }

        // PORTED_RVA: 0x4557b5c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4557b60
        protected override void Disposed()
        {
        }
    }
}
