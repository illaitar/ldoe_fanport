// PORTED_CLASS: Assets.Core.Models.Equip.RewardEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class RewardEquipBehaviour : EquipBehaviour
    {
        private readonly IReward _wearedReward;
        private readonly IReward _removedReward;

        // PORTED_RVA: 0x5dda244
        public RewardEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> wearedNode = descrNode.TryGetNode("weared_reward");
            _wearedReward = FactoryManager.Factory.Build<IReward>(wearedNode.GetString("type"), wearedNode);

            IDictionary<string, object> removedNode = descrNode.TryGetNode("removed_reward");
            _removedReward = FactoryManager.Factory.Build<IReward>(removedNode.GetString("type"), removedNode);
        }

        // PORTED_RVA: 0x5dda4c4
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            return true;
        }

        // PORTED_RVA: 0x5dda4cc
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }

        // PORTED_RVA: 0x5dda4d0
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            _removedReward.Award(entity, entity.Context.Arguments);
        }

        // PORTED_RVA: 0x5dda6a8
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            _wearedReward.Award(entity, entity.Context.Arguments);
        }
    }
}
