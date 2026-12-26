// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PerkUseLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PerkUseLocationAction : LocationActionBase<PerkUseLocationActionDescription>
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x4584c60
        public PerkUseLocationAction(PerkUseLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x4584ce8
        protected override void Disposed()
        {
        }

        // PORTED_RVA: 0x4584cec
        protected override void OnInit()
        {
            _context.Player.PerkSlots[Description.SlotId].UsePerk(_context);
        }

        // PORTED_RVA: 0x4584dd0
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4584e18
        public override void Update(double deltaTime)
        {
        }
    }
}
