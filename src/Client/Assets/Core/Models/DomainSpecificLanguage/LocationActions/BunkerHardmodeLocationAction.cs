// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerHardmodeLocationAction
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerHardmodeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x452aa2c
        public BunkerHardmodeLocationAction(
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

        // PORTED_RVA: 0x452aad4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x452aad8
        protected override void OnStart()
        {
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _characterModel.Position).normalized;
            _characterModel.SetRotation(direction.RotationVector());
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("hard_mode_terminal", null));
            _characterModel.States.Deactivate("player_stealth");
            Complete();
        }

        // PORTED_RVA: 0x452afe0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452afe4
        protected override void Disposed()
        {
        }
    }
}
