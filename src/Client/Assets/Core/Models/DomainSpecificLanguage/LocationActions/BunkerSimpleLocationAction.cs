// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerSimpleLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerSimpleLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _context;
        private ILocationObject _target;

        // PORTED_RVA: 0x452da08
        public ILocationObject Target => _target;

        // PORTED_RVA: 0x452da10
        public BunkerSimpleLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
        }

        // PORTED_RVA: 0x452daa8
        protected override void OnInit()
        {
            string triggerId = _target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            _context.LocationModel.SetTrigger(triggerId, true);
        }

        // PORTED_RVA: 0x452dc3c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x452dc84
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452dc88
        protected override void Disposed()
        {
        }
    }
}
