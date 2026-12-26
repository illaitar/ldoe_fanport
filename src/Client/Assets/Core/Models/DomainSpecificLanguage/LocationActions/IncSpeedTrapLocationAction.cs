// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.IncSpeedTrapLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class IncSpeedTrapLocationAction : LocationActionBase<IncSpeedTrapLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x45693ac
        public IncSpeedTrapLocationAction(IncSpeedTrapLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4569484
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4569488
        protected override void OnStart()
        {
            double slowAmount = _context.References.Amounts[Description.SlowAmountId].Amount.Generate(_context.Player);
            _character.IncSpeedTrapState((float)slowAmount);
            Complete();
        }

        // PORTED_RVA: 0x456963c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4569640
        protected override void Disposed()
        {
        }
    }
}
