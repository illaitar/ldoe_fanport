// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcBunkerReputationLocationAction
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NpcBunkerReputationLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private ILocationObject _owner;
        private ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x45788d4
        public NpcBunkerReputationLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _owner = owner;
        }

        // PORTED_RVA: 0x457896c
        protected override void OnInit()
        {
            Vector3 targetPos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPos = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (new Vector3(targetPos.x, 0f, targetPos.z) - ownerPos).normalized;
            Vector3 rotation = direction.RotationVector();
            _characterModel = (CharacterModel)_owner;
            _characterModel.SetRotation(rotation);
            Context.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("bunker_hard_reputation"));
            _characterModel.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x4578e60
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4578ea8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4578eac
        protected override void Disposed()
        {
        }
    }
}
