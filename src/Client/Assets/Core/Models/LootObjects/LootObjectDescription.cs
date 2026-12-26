// PORTED_CLASS: Assets.Core.Models.LootObjects.LootObjectDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Unlock;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.LootObjects
{
    public class LootObjectDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly IAmount _unlockDuration;
        private readonly string _unlockStartTriggerId;
        private readonly string _unlockEndTriggerId;
        private readonly IRequirement _unlockRequirement;
        private readonly IReward _unlockLocationReward;
        private readonly HashSet<string> _tags;

        public string Inventory { get; }
        public IReward CreationReward { get; }
        public IList<LockDescriptionBase> LockDescriptions { get; }
        public IReward UnlockLootObjectReward { get; }

        // PORTED_RVA: 0x5cce498
        public LootObjectDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Inventory = descrNode.GetString("inventory", "");
            IDictionary<string, object> creationRewardNode = descrNode.TryGetNode("creation_reward");
            CreationReward = creationRewardNode.Count > 0
                ? FactoryManager.Factory.Build<IReward>(creationRewardNode.GetString("type", ""), creationRewardNode)
                : References.Instance.Rewards["empty_reward"].Reward;
            UnlockLootObjectReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("unlock_loot_object_reward"));
            _tags = descrNode.GetHashSetString("tags", Consts.EmptyStringHashSet);
            _unlockDuration = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("unlock_duration", (object)0));
            _unlockStartTriggerId = descrNode.GetString("unlock_start_trigger_id", "");
            _unlockEndTriggerId = descrNode.GetString("unlock_end_trigger_id", "");
            _unlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
            _unlockLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("unlock_location_reward"));
            LockDescriptions = new List<LockDescriptionBase>();
            foreach (IDictionary<string, object> lockNode in descrNode.GetNodeList("lock_descriptions"))
            {
                LockDescriptions.Add(FactoryManager.Factory.Build<LockDescriptionBase>(lockNode.GetString("type", ""), lockNode));
            }
            _ = LockDescriptions.Count;
        }

        // PORTED_RVA: 0x5ccef64
        public bool ContainsAnyTag(ICollection<string> tags)
        {
            return _tags.ContainsAny(tags);
        }

        // PORTED_RVA: 0x5ccefbc
        public bool ContainsTag(string tag)
        {
            return _tags.Contains(tag);
        }

        // PORTED_RVA: 0x5ccf014
        public string GetDefaultLocationObjectId()
        {
            LockDescriptionBase first = LockDescriptions.FirstOrDefault();
            if (first != null && !string.IsNullOrEmpty(first.LocationObjectId))
            {
                return first.LocationObjectId;
            }
            return Id;
        }
    }
}
