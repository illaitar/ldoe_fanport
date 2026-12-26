// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcBunkerLocationAction
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NpcBunkerLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private IActionDescription _actionDescription;
        private BattleContext _battleContext;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private ILocationObject _target;
        private ILocationObject _owner;

        // PORTED_RVA: 0x4578270
        public NpcBunkerLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _target = target;
            _battleContext = context;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", _battleContext.LocationModel);
            _actionDescription = _battleContext.References.Actions["bunker_a_hardmode_door"];
        }

        // PORTED_RVA: 0x45783f4
        protected override void OnInit()
        {
            Vector3 targetPos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPos = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (new Vector3(targetPos.x, 0f, targetPos.z) - ownerPos).normalized;
            ((CharacterModel)_owner).SetRotation(direction.RotationVector());

            if (_actionDescription.Check(_battleContext.Player, _arguments))
            {
                _actionDescription.Make(_battleContext.Player, _arguments);
            }
        }

        // PORTED_RVA: 0x4578884
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45788cc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45788d0
        protected override void Disposed()
        {
        }
    }
}
