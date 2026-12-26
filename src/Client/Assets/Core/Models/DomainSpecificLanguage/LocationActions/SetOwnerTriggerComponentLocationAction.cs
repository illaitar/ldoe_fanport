// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetOwnerTriggerComponentLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetOwnerTriggerComponentLocationAction : LocationActionBase<SetTriggerComponentLocationActionDescription>
    {
        private BattleContext _context;
        private LocationObjectModel _owner;
        private ITriggerComponentDescription _objectTrigger;

        // PORTED_RVA: 0x459c65c
        public SetOwnerTriggerComponentLocationAction(
            SetTriggerComponentLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = (LocationObjectModel)owner;
            _objectTrigger = _owner.Description.Components.Get<ITriggerComponentDescription>(Description.ComponentId);
        }

        // PORTED_RVA: 0x459c7d0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459c7d4
        protected override void OnStart()
        {
            _objectTrigger.SetTrigger(_context.LocationModel, _owner, Description.Value);
            Complete();
        }

        // PORTED_RVA: 0x459c8dc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459c8e0
        protected override void Disposed()
        {
        }
    }
}
