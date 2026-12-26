// PORTED_CLASS: Assets.Core.Models.ToolFinder.TagToolFinder
using System;
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Tool;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.ToolFinder
{
    public class TagToolFinder : ToolFinder
    {
        private readonly string _tag;

        // PORTED_RVA: 0x5b9a9d4
        public override string ToolLabel => _tag;

        // PORTED_RVA: 0x5b9a9dc
        public TagToolFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _tag = descrNode.GetString("tag");
        }

        // PORTED_RVA: 0x5b9aa68
        public override bool CheckTool(CharacterModel character)
        {
            return FindToolStack(_tag, character, out _, out _);
        }

        // PORTED_RVA: 0x5b9afd4
        public override ITool GetTool(CharacterModel character)
        {
            return FindToolStack(_tag, character, out ToolDescription toolDescription, out IInventoryStack toolStack)
                ? GetTool(toolDescription, toolStack)
                : null;
        }

        // PORTED_RVA: 0x5b9b018
        private ITool GetTool(ToolDescription toolDescription, IInventoryStack toolStack)
        {
#pragma warning disable CS8509
            return toolStack switch
            {
                OverheatInventoryStack overheatStack => new OverheatStackTool(toolDescription, overheatStack),
                LimitedInventoryStack limitedStack => new LimitedInventoryTool(toolDescription, limitedStack),
                IDurabilityInventoryStack durabilityStack => new TagDurabilityTool(toolDescription, durabilityStack)
            };
#pragma warning restore CS8509
        }

        // PORTED_RVA: 0x5b9b2b8
        public override string GetFirstAcceptableToolId(References references, CharacterModel character)
        {
            foreach (KeyValuePair<string, InventoryStackDescription> pair in references.InventoryStacks)
            {
                if (pair.Value.Tags.Contains(_tag))
                {
                    return pair.Key;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5b9aa98
        private bool FindToolStack(string tag, CharacterModel character, out ToolDescription toolDescription, out IInventoryStack toolStack)
        {
            IEnumerable<IInventoryStack> inventoryStacks = character.Inventories.GetStacksByTag<IInventoryStack>(tag);
            IEnumerable<IInventoryStack> equipStacks = character.Equip.GetStacksByTag<IInventoryStack>(tag);
            foreach (IInventoryStack stack in new MergeEnumerable<IInventoryStack>(equipStacks, inventoryStacks))
            {
                toolDescription = References.Instance.Items.Get<GatheringItemDescription>(stack.Id).ToolDescription;
                toolStack = stack;
                return true;
            }

            toolDescription = null;
            toolStack = null;
            return false;
        }
    }
}
