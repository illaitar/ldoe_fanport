// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerGeneratorCoomingSoonLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerGeneratorCoomingSoonLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _context;
        private ILocationObject _owner;
        private ILocationObject _target;

        // PORTED_RVA: 0x452a0ac
        public BunkerGeneratorCoomingSoonLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x452a154
        protected override void OnInit()
        {
            Vector3 targetPos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPos = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            ((CharacterModel)_owner).SetLookAngle((targetPos - ownerPos).RotationVector());
        }

        // PORTED_RVA: 0x452a3fc
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x452a444
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452a448
        protected override void Disposed()
        {
        }
    }
}
