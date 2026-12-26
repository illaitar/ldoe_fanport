// PORTED_CLASS: Assets.Core.Models.Equip.CompositeEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class CompositeEquipBehaviour : EquipBehaviour
    {
        public List<IEquipBehaviour> Behaviours { get; } = new List<IEquipBehaviour>();

        // PORTED_RVA: 0x5dd67ac
        public CompositeEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> behaviourNode in descrNode.GetNodeList("behaviours"))
            {
                string type = behaviourNode.GetString("type", "null");
                Behaviours.Add(FactoryManager.Factory.Build<IEquipBehaviour>(type, behaviourNode));
            }
        }

        // PORTED_RVA: 0x5dd6c78
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            for (int i = 0; i < Behaviours.Count; i++)
            {
                if (!Behaviours[i].CheckRemove(entity, stack, other))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5dd6da8
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
            for (int i = 0; i < Behaviours.Count; i++)
            {
                Behaviours[i].Changed(entity, stack);
            }
        }

        // PORTED_RVA: 0x5dd6ec0
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            for (int i = 0; i < Behaviours.Count; i++)
            {
                Behaviours[i].Removed(entity, stack, cell);
            }
        }

        // PORTED_RVA: 0x5dd6fe8
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            for (int i = 0; i < Behaviours.Count; i++)
            {
                Behaviours[i].Weared(entity, stack, cell);
            }
        }
    }
}
