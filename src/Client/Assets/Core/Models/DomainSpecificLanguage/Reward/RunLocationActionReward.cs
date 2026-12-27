// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RunLocationActionReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RunLocationActionReward : Reward
    {
        private readonly string _actionId;
        private readonly bool _runActionFromEntity;

        // PORTED_RVA: 0x471d430
        public RunLocationActionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
            _runActionFromEntity = descrNode.GetBool("run_action_from_entity", false);
        }

        // PORTED_RVA: 0x471d4fc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location != null)
            {
                LocationActionDescriptionBase description = entity.Context.References.LocationActions.Get<LocationActionDescriptionBase>(_actionId);
                ILocationObject target = _runActionFromEntity
                    ? (ILocationObject)entity
                    : entity.Context.Player.Character;
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                    description.Type,
                    new object[] { description, entity.Context.Location.BattleContext, target, null });
                entity.Context.Location.Actions.AddAction(action);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
