// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.PartDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class PartDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4e136fc
        public IRequirement OldPlayersCompleteRequirement { get; }

        // PORTED_RVA: 0x4e13704
        public IReward StartReward { get; }

        // PORTED_RVA: 0x4e1370c
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x4e13714
        public string QuestId { get; }

        // PORTED_RVA: 0x4e1371c
        public ITrophyRoadSyncRewards FreeSyncRewards { get; }

        // PORTED_RVA: 0x4e13724
        public ITrophyRoadSyncRewards PremiumSyncRewards { get; }

        // PORTED_RVA: 0x4e1372c
        public IReward FreeAfterSyncRewards { get; }

        // PORTED_RVA: 0x4e13734
        public IReward PremiumAfterSyncRewards { get; }

        // PORTED_RVA: 0x4e1373c
        public IReward Reward { get; }

        // PORTED_RVA: 0x4e13744
        public IReward PremiumReward { get; }

        // PORTED_RVA: 0x4e1374c
        public PartDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IDictionary<string, object> oldPlayersNode = descrNode.TryGetNode("old_players_complete_requirement");
            OldPlayersCompleteRequirement = oldPlayersNode.Count == 0
                ? Requirement.False
                : BuildTypedDescription<IRequirement>(oldPlayersNode);
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            QuestId = descrNode.GetString("quest", string.Empty);
            FreeSyncRewards = BuildTypedDescription<ITrophyRoadSyncRewards>(descrNode.TryGetNode("free_sync_reward"));
            PremiumSyncRewards = BuildTypedDescription<ITrophyRoadSyncRewards>(descrNode.TryGetNode("premium_sync_reward"));
            FreeAfterSyncRewards = BuildTypedDescription<IReward>(descrNode.TryGetNode("free_after_sync_rewards"));
            PremiumAfterSyncRewards = BuildTypedDescription<IReward>(descrNode.TryGetNode("premium_after_sync_rewards"));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            PremiumReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("premium_reward"));
        }
    }
}
