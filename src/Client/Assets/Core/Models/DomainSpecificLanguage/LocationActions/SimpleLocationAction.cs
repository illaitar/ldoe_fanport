// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SimpleLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SimpleLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public ILocationObject BaseOwner
        {
            // PORTED_RVA: 0x45a6670
            get;
        }

        public ILocationObject BaseTarget
        {
            // PORTED_RVA: 0x45a6678
            get;
        }

        // PORTED_RVA: 0x459b6f0
        public SimpleLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            BaseOwner = owner;
            BaseTarget = target;
        }

        // PORTED_RVA: 0x459b7cc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a6680
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45a66c8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45a66cc
        protected override void Disposed()
        {
        }
    }
}
