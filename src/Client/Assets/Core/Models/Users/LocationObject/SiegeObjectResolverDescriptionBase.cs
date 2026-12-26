// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.SiegeObjectResolverDescriptionBase
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class SiegeObjectResolverDescriptionBase : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607ece4
        public SiegeObjectResolverDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607ece8
        private IInventoryStack FindTool(IReadOnlyDictionary<string, IntPrivate> tools, CharacterModel character)
        {
            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(
                character.Equip.InventoryParts,
                character.Inventories.InventoryParts);

            foreach (KeyValuePair<string, IntPrivate> tool in tools)
            {
                foreach (IInventory inventory in inventories)
                {
                    for (int i = 0; i < inventory.Cells.Count; i++)
                    {
                        IInventoryCell cell = inventory.Cells[i];
                        if (!cell.IsEmpty() && tool.Key == cell.Stack.Id)
                        {
                            return cell.Stack;
                        }
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x607f638
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            IReadOnlyDictionary<string, IntPrivate> tools = ((IBuilding)target).Description.DestructTools.Get(context.LocationModel);
            IInventoryStack tool = FindTool(tools, (CharacterModel)owner);
            return tool.GetDescription().Tags.Contains("c4_explosive")
                ? "start_siege_c4"
                : "siege";
        }
    }
}
