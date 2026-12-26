// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RewardLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RewardLocationAction : DelayLocationAction<RewardActionDescription>
    {
        private readonly global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x45970ec
        public RewardLocationAction(
            RewardActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddObject("location_object", target);
            _arguments.AddEntity("character", _character);
            _arguments.AddEntity("location", context.LocationModel);
            _arguments.Set<IEntity>("player", context.Player);
        }

        // PORTED_RVA: 0x4597260
        protected override void Completed()
        {
            Description.Reward.Award(_context.Player, _arguments);
            base.Completed();
        }
    }
}
