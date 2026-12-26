// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ProxyLocationActionBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class ProxyLocationActionBase<TDescription> : LocationActionBase<TDescription>
        where TDescription : ProxyLocationActionDescription
    {
        protected readonly BattleContext _context;
        protected readonly ILocationObject _owner;
        protected readonly ILocationObject _target;

        // PORTED_RVA: 0x77e1524
        protected ProxyLocationActionBase(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x77e158c
        protected ILocationAction DoAction()
        {
            return DoAction(Description.ProxyLocationActionId);
        }

        // PORTED_RVA: 0x77e15ac
        protected ILocationAction DoAction(string actionId)
        {
            if (string.IsNullOrEmpty(actionId))
            {
                return new EmptyLocationAction(Description, _context, _owner, _target);
            }

            LocationActionDescriptionBase actionDescription = _context.References.LocationActions[actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDescription.Type,
                new object[] { actionDescription, _context, _owner, _target });
            _context.LocationModel.Actions.AddAction(action);
            return action;
        }

        // PORTED_RVA: 0x77e1820
        protected void AwardCancelReward()
        {
            Description.CancelReward.Award(_context.Player, _context.StandardArguments);
        }

        // PORTED_RVA: 0x77e18f0
        protected void AwardSuccessCompleteReward()
        {
            Description.SuccessCompleteReward.Award(_context.Player, _context.StandardArguments);
        }
    }
}
