// PORTED_CLASS: Assets.Core.Models.Builder.Collections.BuildingCollectionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Collections
{
    public class BuildingCollectionDescription : TypedDescription, IBuildingCollectionDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5edeb84
        public bool ImmediateComplete { get; }
        // PORTED_RVA: 0x5edeb8c
        public IRequirement Requirement { get; }
        // PORTED_RVA: 0x5edeb94
        public IDictionary<string, IntPrivate> Collections { get; }
        // PORTED_RVA: 0x5edeb9c
        public IReward CompleteReward { get; }
        // PORTED_RVA: 0x5edeba4
        public IReward AfterCompleteReward { get; }
        // PORTED_RVA: 0x5edebac
        public IReward FailedTryToCompleteReward { get; }
        // PORTED_RVA: 0x5edebb4
        public IReward UpdateReward { get; }
        // PORTED_RVA: 0x5edebbc
        public IInventoriesGetter InventoriesGetter { get; }
        // PORTED_RVA: 0x5edebc4
        public UpdateCollectionAnalyticsConfig UpdateCollectionAnalyticsConfig { get; }
        // PORTED_RVA: 0x5edebcc
        public string CompleteShopPackId { get; }

        // PORTED_RVA: 0x5edebd4
        public BuildingCollectionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            IDictionary<string, object> collectionsNode = descrNode.GetNode("collections");
            Collections = new Dictionary<string, IntPrivate>(collectionsNode.Count);
            foreach (string key in collectionsNode.Keys)
            {
                Collections.Add(key, new IntPrivate(collectionsNode.GetInt(key, 0)));
            }
            CompleteReward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            AfterCompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("after_complete_reward"));
            FailedTryToCompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("failed_try_to_complete_reward"));
            UpdateReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("update_reward"));
            ImmediateComplete = descrNode.GetBool("immediate_complete", true);
            InventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode.TryGetNode("inventories_getter"));
            UpdateCollectionAnalyticsConfig = new UpdateCollectionAnalyticsConfig(descrNode.TryGetNode("update_collection_analytics_config"));
            CompleteShopPackId = descrNode.GetString("complete_shop_pack_id", string.Empty);
        }
    }
}
