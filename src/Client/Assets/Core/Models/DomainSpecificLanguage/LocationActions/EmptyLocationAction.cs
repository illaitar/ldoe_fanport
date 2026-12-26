// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EmptyLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EmptyLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public BattleContext Context
        {
            // PORTED_RVA: 0x4556f7c
            get;
            // PORTED_RVA: 0x4556f84
            private set;
        }

        public ILocationObject Owner
        {
            // PORTED_RVA: 0x4556f8c
            get;
            // PORTED_RVA: 0x4556f94
            private set;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x4556f9c
            get;
            // PORTED_RVA: 0x4556fa4
            private set;
        }

        // PORTED_RVA: 0x4556fac
        public EmptyLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Context = context;
            Owner = owner;
            Target = target;
        }

        // PORTED_RVA: 0x4557054
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4557058
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45570a0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45570a4
        protected override void Disposed()
        {
        }
    }
}
