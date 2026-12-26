// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTerminalPoliceRewardDistributorLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTerminalPoliceRewardDistributorLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x45c9c24
        public UseTerminalPoliceRewardDistributorLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _owner = owner;
            _battleContext = context;
        }

        // PORTED_RVA: 0x45c9ccc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45c9cd0
        protected override void OnStart()
        {
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            _characterModel = (CharacterModel)_owner;
            _characterModel.SetRotation(direction.normalized.RotationVector());
            _characterModel.States.Deactivate("player_stealth");
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("reward_chest"));
            Complete();
        }

        // PORTED_RVA: 0x45ca1d8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45ca1dc
        protected override void Disposed()
        {
        }
    }
}
