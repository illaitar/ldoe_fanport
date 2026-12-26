// PORTED_CLASS: Assets.Core.Models.Equip.PetPerksEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;

namespace Assets.Core.Models.Equip
{
    public class PetPerksEquipBehaviour : EquipBehaviour
    {
        // PORTED_RVA: 0x5dd9968
        public PetPerksEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5dd9970
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            return true;
        }

        // PORTED_RVA: 0x5dd9978
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            if (!(stack is PetInventoryStack petStack))
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddObject("cell", cell);
            foreach (string perk in petStack.Perks)
            {
                References.Instance.PetPerks[perk].ApplyReward.Award(entity, args);
            }
        }

        // PORTED_RVA: 0x5dd9ddc
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            if (!(stack is PetInventoryStack petStack))
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddObject("cell", cell);
            foreach (string perk in petStack.Perks)
            {
                References.Instance.PetPerks[perk].CancelReward.Award(entity, args);
            }
        }

        // PORTED_RVA: 0x5dda240
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }
    }
}
