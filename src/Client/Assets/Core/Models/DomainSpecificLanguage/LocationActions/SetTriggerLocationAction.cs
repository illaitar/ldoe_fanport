// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetTriggerLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetTriggerLocationAction : LocationActionBase<SetTriggerLocationActionDescription>
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x459ccac
        public SetTriggerLocationAction(
            SetTriggerLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x459cd34
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459cd38
        protected override void OnStart()
        {
            _context.LocationModel.SetTrigger(Description.TriggerId, Description.State, false);
            Complete();
        }

        // PORTED_RVA: 0x459cdbc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459cdc0
        protected override void Disposed()
        {
        }
    }
}
