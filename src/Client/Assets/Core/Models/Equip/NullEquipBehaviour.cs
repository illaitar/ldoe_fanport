// PORTED_CLASS: Assets.Core.Models.Equip.NullEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Equip
{
    public class NullEquipBehaviour : EquipBehaviour
    {
        // PORTED_RVA: 0x5dd994c
        public NullEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5dd9954
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }

        // PORTED_RVA: 0x5dd9958
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            return true;
        }

        // PORTED_RVA: 0x5dd9960
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
        }

        // PORTED_RVA: 0x5dd9964
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
        }
    }
}
