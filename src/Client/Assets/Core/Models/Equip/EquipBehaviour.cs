// PORTED_CLASS: Assets.Core.Models.Equip.EquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Equip
{
    public abstract class EquipBehaviour : IEquipBehaviour
    {
        // PORTED_RVA: 0x5dd5968
        protected EquipBehaviour(IDictionary<string, object> descrNode)
        {
        }

        public abstract void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell);
        public abstract void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell);
        public abstract void Changed(IEntity entity, IInventoryStack stack);
        public abstract bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other);
    }
}
