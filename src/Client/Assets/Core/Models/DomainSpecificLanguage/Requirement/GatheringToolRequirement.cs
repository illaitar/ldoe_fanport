// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.GatheringToolRequirement
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class GatheringToolRequirement : Requirement
    {
        private readonly string _toolTag;

        // PORTED_RVA: 0x4760f3c
        public GatheringToolRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _toolTag = descrNode.GetString("tool_tag", "");
        }

        // PORTED_RVA: 0x4760ff0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = entity.Get<CharacterModel>("character");
            IEnumerable<IDurabilityInventoryStack> inventoryTools = character.Inventories.GetStacksByTag<IDurabilityInventoryStack>(_toolTag);
            IEnumerable<IDurabilityInventoryStack> equipTools = character.Equip.GetStacksByTag<IDurabilityInventoryStack>(_toolTag);
            foreach (IDurabilityInventoryStack tool in new MergeEnumerable<IDurabilityInventoryStack>(equipTools, inventoryTools))
            {
                if (tool.Durability > 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
