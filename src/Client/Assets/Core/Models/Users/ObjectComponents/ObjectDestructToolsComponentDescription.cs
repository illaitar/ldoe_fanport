// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ObjectDestructToolsComponentDescription
using System;
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ObjectDestructToolsComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb42c8
        public Dictionary<string, IntPrivate> DestructTools { get; }

        // PORTED_RVA: 0x5fb42d0
        public ObjectDestructToolsComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DestructTools = new Dictionary<string, IntPrivate>();
            foreach (object obj in descrNode.GetObjectList("destruct_tools"))
            {
                IList<object> pair = (IList<object>)obj;
                string toolId = pair[0].ToString();
                int value = Convert.ToInt32(pair[1]);
                DestructTools.Add(toolId, new IntPrivate(value));
            }
        }

        // PORTED_RVA: 0x5fb47f4
        public bool FindTool(CharacterModel character, out IInventoryStack toolStack, out IInventoryCell toolCell)
        {
            toolStack = null;
            toolCell = null;
            if (DestructTools.Count == 0)
            {
                return false;
            }
            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(character.Equip.InventoryParts, character.Inventories.InventoryParts);
            foreach (KeyValuePair<string, IntPrivate> destructTool in DestructTools)
            {
                foreach (IInventory inventory in inventories)
                {
                    for (int i = 0; i < inventory.Cells.Count; i++)
                    {
                        IInventoryCell cell = inventory.Cells[i];
                        if (!cell.IsEmpty() && destructTool.Key == cell.Stack.Id)
                        {
                            toolStack = cell.Stack;
                            toolCell = cell;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5fb509c
        public void UseTool(ITool tool, IEntity entity, IArguments arguments)
        {
            int modifier = DestructTools[tool.Description.Id].GetValue();
            tool.Use(entity, arguments, modifier);
        }

        // PORTED_RVA: 0x5fb51f4
        public int GetDamage(ITool tool)
        {
            return tool.Description.ToolDamage;
        }

        // PORTED_RVA: 0x5fb529c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb52a0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
