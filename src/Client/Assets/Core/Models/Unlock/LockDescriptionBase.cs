// PORTED_CLASS: Assets.Core.Models.Unlock.LockDescriptionBase
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Unlock
{
    public abstract class LockDescriptionBase : Description.Description
    {
        // PORTED_RVA: 0x5b7df40
        public string Type { get; }

        // PORTED_RVA: 0x5b7df48
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x5b7df50
        public IRequirement UnlockRequirement { get; }

        // PORTED_RVA: 0x5b7df58
        public IReward UnlockLocationReward { get; }

        // PORTED_RVA: 0x5b7cd04
        protected LockDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Type = descrNode.GetString("type");
            LocationObjectId = descrNode.GetString("location_object_id");
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
            UnlockLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("unlock_location_reward"));
        }
    }
}
