// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DeconstructFurnitureLocationAction
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DeconstructFurnitureLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly DeconstructForRewardFurnitureBuilding _building;

        // PORTED_RVA: 0x454a22c
        public DeconstructFurnitureLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _building = (DeconstructForRewardFurnitureBuilding)target;
        }

        // PORTED_RVA: 0x454a2f4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x454a2f8
        protected override void OnStart()
        {
            _building.Deconstruct();
            Complete();
        }

        // PORTED_RVA: 0x454a354
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x454a358
        protected override void Disposed()
        {
        }
    }
}
