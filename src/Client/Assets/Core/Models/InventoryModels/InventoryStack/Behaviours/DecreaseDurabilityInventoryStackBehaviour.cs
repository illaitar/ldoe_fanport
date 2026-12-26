// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.DecreaseDurabilityInventoryStackBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class DecreaseDurabilityInventoryStackBehaviour : InventoryStackBehaviourDescription<IDurabilityInventoryStack>
    {
        private readonly double _period;
        private readonly int _decreaseAmount;
        private readonly string _tsResourceId;

        // PORTED_RVA: 0x5dab890
        public DecreaseDurabilityInventoryStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _period = descrNode.GetDouble("period", 0.0);
            _decreaseAmount = descrNode.GetInt("decrease_amount", 0);
            _tsResourceId = descrNode.GetString("ts_resource_id", "");
        }

        // PORTED_RVA: 0x5dab9a4
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            IResource tsResource = stack.BehavioursData[_tsResourceId];
            if (tsResource.GetAmount() <= 0.0)
            {
                tsResource.SetAmount(entity.Context.TsNow.Now);
            }
        }

        // PORTED_RVA: 0x5dabc4c
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IDurabilityInventoryStack stack, double deltaTime)
        {
            IResource tsResource = stack.BehavioursData[_tsResourceId];
            double lastTs = tsResource.GetAmount();
            double now = context.TsNow.Now;
            if (now - lastTs >= _period)
            {
                int ticks = (int)((now - lastTs) / _period);
                tsResource.SetAmount(lastTs + _period * ticks);
                stack.ChangeDurability(-(ticks * _decreaseAmount));
                if (stack.Durability < 1)
                {
                    inventoryCell.Clear();
                }
            }
        }

        // PORTED_RVA: 0x5dac018
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
        }
    }
}
