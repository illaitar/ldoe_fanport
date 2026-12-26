// PORTED_CLASS: Assets.Core.Models.Equip.WeaponEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Equip
{
    public class WeaponEquipBehaviour : EquipBehaviour
    {
        // PORTED_RVA: 0x5ddc988
        public WeaponEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ddc990
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            return true;
        }

        // PORTED_RVA: 0x5ddc998
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            if (stack is WeaponInventoryStack weaponStack && weaponStack.Durability > 0)
            {
                weaponStack.Equip(entity);
            }
        }

        // PORTED_RVA: 0x5ddca4c
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            if (stack is WeaponInventoryStack weaponStack)
            {
                weaponStack.UnEquip(entity);
            }
        }

        // PORTED_RVA: 0x5ddcad8
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
            if (stack is WeaponInventoryStack weaponStack && weaponStack.Durability == 0)
            {
                weaponStack.UnEquip(entity);
            }
        }
    }
}
