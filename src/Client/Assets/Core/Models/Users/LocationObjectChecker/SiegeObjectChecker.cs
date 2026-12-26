// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SiegeObjectChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class SiegeObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606627c
        public SiegeObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60662bc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            if (!context.LocationModel.CheckTrigger("siege"))
            {
                return false;
            }
            IBuilding building = (IBuilding)target;
            if (building.IsBroken)
            {
                return false;
            }
            IReadOnlyDictionary<string, IntPrivate> tools = building.Description.DestructTools.Get(context.LocationModel);
            if (FindTool(tools, (CharacterModel)owner, out _))
            {
                return true;
            }
            if (tools.Count < 1)
            {
                reasoner.AddReason(1000, "break_walls_notify_dialog");
            }
            else
            {
                Arguments.Arguments arguments = new Arguments.Arguments();
                arguments.AddString("tool", tools.First().Key);
                reasoner.AddReason(1000, "required_tool", arguments);
            }
            return false;
        }

        // PORTED_RVA: 0x6066900
        private bool FindTool(IReadOnlyDictionary<string, IntPrivate> tools, CharacterModel character, out IInventoryStack toolStack)
        {
            toolStack = null;
            if (tools.Count == 0)
            {
                return false;
            }
            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(character.Equip.InventoryParts, character.Inventories.InventoryParts);
            foreach (KeyValuePair<string, IntPrivate> tool in tools)
            {
                foreach (IInventory inventory in inventories)
                {
                    for (int i = 0; i < inventory.Cells.Count; i++)
                    {
                        IInventoryCell cell = inventory.Cells[i];
                        if (!cell.IsEmpty() && tool.Key == cell.Stack.Id)
                        {
                            toolStack = cell.Stack;
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
