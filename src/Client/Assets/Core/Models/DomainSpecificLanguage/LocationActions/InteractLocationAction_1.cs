// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.InteractLocationAction`1
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class InteractLocationAction<TDescription> : LocationActionBase<TDescription> where TDescription : LocationActionDescriptionBase
    {
        public ILocationObject Owner
        {
            // PORTED_RVA: 0x6cfccb8
            get;
            // PORTED_RVA: 0x6cfccc0
            private set;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x6cfccc8
            get;
            // PORTED_RVA: 0x6cfccd0
            private set;
        }

        protected BattleContext BattleContext
        {
            // PORTED_RVA: 0x6cfccd8
            get;
            // PORTED_RVA: 0x6cfcce0
            private set;
        }

        // PORTED_RVA: 0x6cfcce8
        public InteractLocationAction(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = target;
            Owner = owner;
            BattleContext = context;
        }

        // PORTED_RVA: 0x6cfcd50
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x6cfcd54
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x6cfcd70
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x6cfcd74
        protected override void Disposed()
        {
        }
    }
}
