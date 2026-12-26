using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class EquipInventoryCell : TagInventoryCell
    {
        public EquipInventoryCell(IEntity entity, string id, int inventoryIndex, TagInventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
            : base(entity, id, inventoryIndex, description, owned, initNode)
        {
        }

        public override bool CheckRemove(IInventoryCell other)
        {
            if (!CanRemoveFromCell())
            {
                return false;
            }
            if (IsEmpty())
            {
                return false;
            }
            if (References.Instance.Items.Get<ItemDescription>(Stack.Id) is EquipItemDescription equipItemDescription)
            {
                return equipItemDescription.EquipBehaviour.CheckRemove(Entity, Stack, other);
            }
            return false;
        }

        public override void Add(IInventoryStack stack)
        {
            var (stackId, stackAmount) = AddWithoutHandlers(stack);
            if (References.Instance.Items.Get<ItemDescription>(Stack.Id) is EquipItemDescription equipItemDescription)
            {
                equipItemDescription.EquipBehaviour.Weared(Entity, Stack, this);
            }
            Handle(stackId, stackAmount);
        }

        public override void Clear()
        {
            if (!IsEmpty() && References.Instance.Items.Get<ItemDescription>(Stack.Id) is EquipItemDescription equipItemDescription)
            {
                equipItemDescription.EquipBehaviour.Removed(Entity, Stack, this);
            }
            base.Clear();
        }

        public override void Exchange(IInventoryStack stack)
        {
            if (Tag == "backpack" || Tag == "dog_backpack")
            {
                if (!IsEmpty())
                {
                    IInventories inventories = Entity.Get<IInventories>("inventories");
                    IInventory oldPart = inventories.InventoryParts[1];
                    Clear();
                    Add(stack);
                    IInventory newPart = inventories.InventoryParts[1];
                    for (int i = 0; i < oldPart.Cells.Count && i < newPart.Cells.Count; i++)
                    {
                        if (!oldPart.Cells[i].IsEmpty())
                        {
                            inventories.Add(oldPart.Cells[i].Stack, 1, i);
                        }
                    }
                    return;
                }
            }
            else if (!IsEmpty() && TryGetInventoryExpansion(out InventoryExpansionBehaviour behaviour))
            {
                IInventories inventories = Entity.Get<IInventories>(behaviour.InventoryId);
                List<KeyValuePair<int, IInventoryStack>> carried = behaviour.CaptureCarriedStacks(Entity);
                Clear();
                Add(stack);
                if (TryGetInventoryExpansion(out InventoryExpansionBehaviour newBehaviour))
                {
                    newBehaviour.RestoreCarriedStacks(Entity, carried);
                    return;
                }
                foreach (KeyValuePair<int, IInventoryStack> pair in carried)
                {
                    inventories.Add(pair.Value);
                }
                return;
            }
            base.Exchange(stack);
        }

        private bool TryGetInventoryExpansion(out InventoryExpansionBehaviour behaviour)
        {
            behaviour = null;
            if (References.Instance.Items.TryGetValue(Stack.Id, out ItemDescription itemDescription)
                && itemDescription is EquipItemDescription equipItemDescription
                && equipItemDescription.EquipBehaviour is InventoryExpansionBehaviour expansionBehaviour)
            {
                behaviour = expansionBehaviour;
                return true;
            }
            return false;
        }

        protected override void OnStackChanged(IInventoryStack stack)
        {
            base.OnStackChanged(stack);
            if (References.Instance.Items.Get<ItemDescription>(Stack.Id) is EquipItemDescription equipItemDescription)
            {
                equipItemDescription.EquipBehaviour.Changed(Entity, stack);
            }
        }
    }
}
