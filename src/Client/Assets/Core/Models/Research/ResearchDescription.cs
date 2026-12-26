// PORTED_CLASS: Assets.Core.Models.Research.ResearchDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Views.BlockReasons;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Research
{
    public class ResearchDescription : global::Assets.Core.Models.Description.Description, IResearchDescription, IDescription, IIdentified
    {
        private readonly ViewBlockReasonDescriptionsCollection _reasons;

        // PORTED_RVA: 0x5c446d8
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5c446e0
        public IPrice Price { get; }

        // PORTED_RVA: 0x5c446e8
        public IReward ClearReward { get; }

        // PORTED_RVA: 0x5c446f0
        public int StartShowTs { get; }

        // PORTED_RVA: 0x5c446f8
        public int EndShowTs { get; }

        // PORTED_RVA: 0x5c44700
        public IReward Reward { get; }

        // PORTED_RVA: 0x5c44708
        public bool Discover { get; }

        // PORTED_RVA: 0x5c44710
        public ResearchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> requirementNode = descrNode.GetNode("requirement");
            IDictionary<string, object> priceNode = descrNode.GetNode("price");
            IDictionary<string, object> clearRewardNode = descrNode.GetNode("clear_reward");
            Requirement = FactoryManager.Factory.Build<IRequirement>(requirementNode.GetString("type", string.Empty), new object[] { requirementNode });
            Price = FactoryManager.Factory.Build<IPrice>(priceNode.GetString("type", string.Empty), new object[] { priceNode });
            ClearReward = FactoryManager.Factory.Build<IReward>(clearRewardNode.GetString("type", string.Empty), new object[] { clearRewardNode });
            Discover = descrNode.GetBool("discover", false);
            StartShowTs = descrNode.GetInt("start_show_ts", -1);
            EndShowTs = descrNode.GetInt("end_show_ts", -1);
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            _reasons = new ViewBlockReasonDescriptionsCollection(descrNode.GetNodeList("reasons"));
        }

        // PORTED_RVA: 0x5c44bf4
        public string GetReasonDescriptionLocalized(Player player)
        {
            return _reasons.GetReasonDescriptionLocalized(player);
        }

        // PORTED_RVA: 0x5c44c0c
        public bool CheckShow(Player player)
        {
            if (StartShowTs < 0)
            {
                return true;
            }
            return player.TimeNow > StartShowTs && player.TimeNow < EndShowTs;
        }
    }
}
