// PORTED_CLASS: Core.Models.LocationActions.LocationObjectAction`1
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Core.Models.LocationActions
{
    public abstract class LocationObjectAction<TDescription> : LocationActionBase<TDescription>
        where TDescription : LocationActionDescriptionBase
    {
        protected readonly BattleContext _context;
        protected readonly ILocationObject _owner;
        protected readonly ILocationObject _target;

        // PORTED_RVA: 0x7458bc4
        protected LocationObjectAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x7458c20
        protected override void OnStart()
        {
        }
    }
}
