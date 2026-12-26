// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.PeriodicRewardInventoryStackBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class PeriodicRewardInventoryStackBehaviour : InventoryStackBehaviourDescription<IInventoryStack>
    {
        private readonly double _period;
        private readonly IReward _reward;
        private readonly string _tsResourceId;

        // PORTED_RVA: 0x5dacfb8
        public PeriodicRewardInventoryStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _period = descrNode.GetDouble("period", 0.0);
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            _reward = FactoryManager.Instance.Build<IReward>(rewardNode.GetString("type", ""), rewardNode);
            _tsResourceId = descrNode.GetString("ts_resource_id", "");
        }

        // PORTED_RVA: 0x5dad1d4
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            IResource tsResource = stack.BehavioursData[_tsResourceId];
            if (tsResource.GetAmount() <= 0.0)
            {
                tsResource.SetAmount(entity.Context.TsNow.Now);
            }
        }

        // PORTED_RVA: 0x5dad47c
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
            IResource tsResource = stack.BehavioursData[_tsResourceId];
            double lastTs = tsResource.GetAmount();
            double now = context.TsNow.Now;
            if (now - lastTs < _period)
            {
                return;
            }
            int ticks = (int)((now - lastTs) / _period);
            tsResource.SetAmount(lastTs + _period * ticks);
            if (inventoryCell.Entity is CharacterModel character)
            {
                _reward.Award(character, context.Arguments);
            }
        }

        // PORTED_RVA: 0x5dad8a0
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
        }
    }
}
