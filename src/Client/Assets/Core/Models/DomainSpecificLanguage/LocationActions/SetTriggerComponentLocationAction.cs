// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetTriggerComponentLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetTriggerComponentLocationAction : LocationActionBase<SetTriggerComponentLocationActionDescription>
    {
        private BattleContext _context;
        private LocationObjectModel _target;
        private ITriggerComponentDescription _objectTrigger;

        // PORTED_RVA: 0x459ca9c
        public SetTriggerComponentLocationAction(
            SetTriggerComponentLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _objectTrigger = _target.Description.Components.Get<ITriggerComponentDescription>(Description.ComponentId);
        }

        // PORTED_RVA: 0x459cb98
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459cb9c
        protected override void OnStart()
        {
            _objectTrigger.SetTrigger(_context.LocationModel, _target, Description.Value);
            Complete();
        }

        // PORTED_RVA: 0x459cca4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459cca8
        protected override void Disposed()
        {
        }
    }
}
