// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour;
using Assets.Core.Models.InventoryModels.InventoryStack.Behaviours;
using Assets.Core.Models.InventoryModels.InventoryStack.Cost;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class InventoryStackDescription : TypedDescription
    {
        // PORTED_RVA: 0x5d7dd80
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x5d7dd88
        public bool Useable { get; }

        // PORTED_RVA: 0x5d7dd90
        public IInventoryItemBehaviour UseBehaviour { get; }

        // PORTED_RVA: 0x5d7dd98
        public int SortingOrder { get; }

        // PORTED_RVA: 0x5d7dda0
        public IInventoryStackCost Cost { get; }

        // PORTED_RVA: 0x5d7dda8
        public string ContentCategoryTag { get; }

        // PORTED_RVA: 0x5d7ddb0
        public ThrowDataDescription ThrowData { get; }

        // PORTED_RVA: 0x5d7ddb8
        public Dictionary<string, NetToCatchDescription> NetToCatch { get; }

        // PORTED_RVA: 0x5d7ddc0
        public Descriptions<IInventoryStackBehaviourDescription> Behaviours { get; }

        // PORTED_RVA: 0x5d7ddc8
        public List<InventoryStackReputationDescription> Reputation { get; }

        // PORTED_RVA: 0x5d7ddd0
        public NewInventoryStackAnalyticsDescription NewInventoryStackAnalytics { get; }

        // PORTED_RVA: 0x5d7baa8
        public InventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Useable = descrNode.GetBool("useable", false);
            IDictionary<string, object> useBehaviourNode = descrNode.TryGetNode("use_behaviour");
            UseBehaviour = FactoryManager.Instance.Build<IInventoryItemBehaviour>(useBehaviourNode.GetString("type", "null"), useBehaviourNode);
            Tags = descrNode.GetHashSetString("tags");
            SortingOrder = descrNode.GetInt("sorting_order", 0);
            IDictionary<string, object> costNode = descrNode.TryGetNode("cost");
            string costType = costNode.GetString("type", "");
            Cost = FactoryManager.Instance.Build<IInventoryStackCost>(costType, costType, costNode);
            ContentCategoryTag = descrNode.GetString("content_category_tag", "");
            ThrowData = descrNode.ContainsKey("throw_data") ? new ThrowDataDescription(descrNode.GetNode("throw_data")) : null;
            IDictionary<string, object> netToCatchNode = descrNode.TryGetNode("net_to_catch");
            if (netToCatchNode.Count > 0)
            {
                NetToCatch = new Dictionary<string, NetToCatchDescription>();
                foreach (KeyValuePair<string, object> entry in netToCatchNode)
                {
                    NetToCatch[entry.Key] = new NetToCatchDescription((IDictionary<string, object>)entry.Value);
                }
            }
            Behaviours = CreateTypedDescriptions<IInventoryStackBehaviourDescription>(descrNode.TryGetNode("behaviours"));
            IDictionary<string, object> analyticsNode = descrNode.TryGetNode("new_inventory_stack_analytics");
            if (analyticsNode.Count > 0)
            {
                NewInventoryStackAnalytics = new NewInventoryStackAnalyticsDescription(analyticsNode);
            }
            IList<IDictionary<string, object>> reputationNodes = descrNode.GetNodeList("reputation");
            if (reputationNodes.Count > 0)
            {
                Reputation = new List<InventoryStackReputationDescription>(reputationNodes.Count);
                foreach (IDictionary<string, object> reputationNode in reputationNodes)
                {
                    Reputation.Add(new InventoryStackReputationDescription(reputationNode));
                }
            }
        }
    }
}
