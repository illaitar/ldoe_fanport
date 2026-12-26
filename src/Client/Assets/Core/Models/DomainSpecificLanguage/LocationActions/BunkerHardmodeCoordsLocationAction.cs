// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerHardmodeCoordsLocationAction
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerHardmodeCoordsLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x452a44c
        public BunkerHardmodeCoordsLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            _target = target;
            _characterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x452a4f4
        protected override void OnInit()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _characterModel.Position).normalized;
            _characterModel.SetRotation(direction.RotationVector());
            _characterModel.States.Deactivate("player_stealth");
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("terminal_coords", null));
        }

        // PORTED_RVA: 0x452a9dc
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x452aa24
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452aa28
        protected override void Disposed()
        {
        }
    }
}
