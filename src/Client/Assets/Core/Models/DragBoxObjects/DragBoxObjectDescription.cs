// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.DragBoxObjectDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DragBoxObjects
{
    public class DragBoxObjectDescription : global::Assets.Core.Models.Description.Description
    {
        public IRequirement TakeRequirement { get; private set; }
        public IRequirement BrokenTakeRequirement { get; private set; }
        public IReward BrokenReward { get; private set; }
        public InventoryStackDescription StackDescription { get; private set; }
        public bool IsUpdateDurability { get; private set; }

        // PORTED_RVA: 0x5df91dc
        public DragBoxObjectDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IsUpdateDurability = descrNode.GetBool("is_update_durability", false);
            IDictionary<string, object> takeNode = descrNode.GetNode("take_requirement");
            TakeRequirement = FactoryManager.Factory.Build<IRequirement>(takeNode.GetString("type", ""), takeNode);
            IDictionary<string, object> brokenTakeNode = descrNode.GetNode("broken_take_requirement");
            BrokenTakeRequirement = FactoryManager.Factory.Build<IRequirement>(brokenTakeNode.GetString("type", ""), brokenTakeNode);
            IDictionary<string, object> brokenRewardNode = descrNode.GetNode("broken_reward");
            BrokenReward = FactoryManager.Factory.Build<IReward>(brokenRewardNode.GetString("type", ""), brokenRewardNode);
            StackDescription = References.Instance.InventoryStacks[descrNode.GetString("stack", "")];
        }
    }
}
