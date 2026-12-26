// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.BunkerHardReputationViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class BunkerHardReputationViewDescription
    {
        public Dictionary<string, BunkerHardReputationRewardViewDescription> Rewards = new Dictionary<string, BunkerHardReputationRewardViewDescription>();

        // PORTED_RVA: 0x50c3fac
        // PORTED_RVA: 0x50c3fb4
        public List<string> PriceStackIds { get; private set; }

        // PORTED_RVA: 0x50c3fbc
        // PORTED_RVA: 0x50c3fc4
        public string DefaultRewardIcon { get; private set; }

        // PORTED_RVA: 0x50c3fcc
        // PORTED_RVA: 0x50c3fd4
        public string DefaultRewardStackId { get; private set; }

        // PORTED_RVA: 0x50c3fdc
        // PORTED_RVA: 0x50c3fe4
        public string RewardActionId { get; private set; }

        // PORTED_RVA: 0x50c3fec
        // PORTED_RVA: 0x50c3ff4
        public string LevelResourceId { get; private set; }

        // PORTED_RVA: 0x50c3ffc
        // PORTED_RVA: 0x50c4004
        public string CountResourceId { get; private set; }

        // PORTED_RVA: 0x50c400c
        // PORTED_RVA: 0x50c4014
        public string ExperienceResourceId { get; private set; }

        // PORTED_RVA: 0x50c401c
        // PORTED_RVA: 0x50c4024
        public string DefaultRewardCaption { get; private set; }

        // PORTED_RVA: 0x50c402c
        // PORTED_RVA: 0x50c4034
        public string DefaultRewardDescription { get; private set; }

        // PORTED_RVA: 0x50c403c
        public BunkerHardReputationViewDescription(IDictionary<string, object> descrNode)
        {
            PriceStackIds = descrNode.GetStringList("price_stack_ids");
            DefaultRewardIcon = descrNode.GetString("default_reward_icon", string.Empty);
            DefaultRewardStackId = descrNode.GetString("default_reward_stack_id", string.Empty);
            DefaultRewardCaption = descrNode.GetString("default_reward_caption", string.Empty);
            DefaultRewardDescription = descrNode.GetString("default_reward_description", string.Empty);
            RewardActionId = descrNode.GetString("reward_action_id", string.Empty);
            LevelResourceId = descrNode.GetString("level_resource_id", string.Empty);
            CountResourceId = descrNode.GetString("count_resource_id", string.Empty);
            ExperienceResourceId = descrNode.GetString("experience_resource_id", string.Empty);

            IDictionary<string, object> rewardsNode = descrNode.GetNode("rewards");
            foreach (KeyValuePair<string, object> kvp in rewardsNode)
            {
                Rewards[kvp.Key] = new BunkerHardReputationRewardViewDescription(rewardsNode.GetNode(kvp.Key));
            }
        }
    }
}
