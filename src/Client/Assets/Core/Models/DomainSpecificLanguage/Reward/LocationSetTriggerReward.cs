// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationSetTriggerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationSetTriggerReward : Reward
    {
        private readonly bool _value;
        private readonly string _triggerId;

        // PORTED_RVA: 0x47028e4
        public LocationSetTriggerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _triggerId = descrNode.GetString("trigger_id", "");
            _value = descrNode.GetBool("value", false);
        }

        // PORTED_RVA: 0x47031bc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel locationModel = entity as LocationModel ?? entity.Context.Location;
            string triggerId = GetTriggerId(locationModel, entity, arguments);
            locationModel.SetTrigger(triggerId, _value);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x470331c
        protected virtual string GetTriggerId(LocationModel locationModel, IEntity entity, IArguments arguments)
        {
            return _triggerId;
        }
    }
}
