// PORTED_CLASS: Assets.Core.Models.Equip.BackpackEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Equip
{
    public class BackpackEquipBehaviour : EquipBehaviour
    {
        public string BackpackInventoryId { get; private set; }

        // PORTED_RVA: 0x5dd58dc
        public BackpackEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            BackpackInventoryId = descrNode.GetString("inventory");
        }

        // PORTED_RVA: 0x5dd5970
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            IInventories inventories = entity.Get<IInventories>("inventories");
            inventories.AddInventory(new Inventory(
                entity,
                BackpackInventoryId,
                inventories.InventoryParts.Count,
                References.Instance.Inventories[BackpackInventoryId],
                inventories.Owned,
                new Dictionary<string, object>()));
        }

        // PORTED_RVA: 0x5dd5c90
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            entity.Get<IInventories>("inventories").RemoveInventory(1);
        }

        // PORTED_RVA: 0x5dd5ddc
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }

        // PORTED_RVA: 0x5dd5de0
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            IInventories inventories = entity.Get<IInventories>("inventories");
            if (other != null && other.InventoryIndex != 0 && other.Entity == entity)
            {
                return false;
            }

            return HaveEnoughSpace(entity, inventories, other);
        }

        // PORTED_RVA: 0x5dd5fc8
        private bool HaveEnoughSpace(IEntity entity, IInventories inventories, IInventoryCell other)
        {
            References references = entity.Context.References;
            IEither<Unit, BackpackEquipBehaviour> either = TryGetBackpackBehaviourFromCell(references, other);
            if (either.IsLeft)
            {
                return inventories.OccupiedCellsCount(1) == 0;
            }

            int lastNotEmptyCellIndex = FindLastNotEmptyCellIndex(inventories.InventoryParts[1]);
            return lastNotEmptyCellIndex < references.Inventories[either.AsRight.BackpackInventoryId].Cells.Count;
        }

        // PORTED_RVA: 0x5dd62e4
        private IEither<Unit, BackpackEquipBehaviour> TryGetBackpackBehaviourFromCell(References references, IInventoryCell cell)
        {
            if (cell != null && !cell.IsEmpty())
            {
                if (references.Items.TryGetValue(cell.Stack.Id, out ItemDescription itemDescription) &&
                    itemDescription is EquipItemDescription equipItemDescription &&
                    equipItemDescription.EquipBehaviour is BackpackEquipBehaviour backpackBehaviour)
                {
                    return new Right<Unit, BackpackEquipBehaviour>(backpackBehaviour);
                }
            }

            return new Left<Unit, BackpackEquipBehaviour>(Unit.unit);
        }

        // PORTED_RVA: 0x5dd65cc
        private int FindLastNotEmptyCellIndex(IInventory inventory)
        {
            for (int i = inventory.Cells.Count - 1; i >= 0; i--)
            {
                if (!inventory.Cells[i].IsEmpty())
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
