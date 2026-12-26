// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AddOwnerPointOfInterestLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AddOwnerPointOfInterestLocationAction : LocationObjectAction<AddOwnerPointOfInterestLocationActionDescription>
    {
        // PORTED_RVA: 0x4519278
        public AddOwnerPointOfInterestLocationAction(
            AddOwnerPointOfInterestLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45192f0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45192f4
        protected override void OnStart()
        {
            _context.LocationModel.AddPointOfInterest(Description.PointId, _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value);
            Complete();
        }

        // PORTED_RVA: 0x451943c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4519440
        protected override void Disposed()
        {
        }
    }
}
