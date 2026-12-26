// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.ExpiringInventoryStackBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class ExpiringInventoryStackBehaviour : InventoryStackBehaviourDescription<IInventoryStack>
    {
        private readonly string _tsResourceId;

        // PORTED_RVA: 0x5dac870
        public IAmount ExpiringTs { get; }

        // PORTED_RVA: 0x5dac878
        public ExpiringInventoryStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ExpiringTs = FactoryManager.Instance.Build<IAmount>(descrNode.GetValue<object>("expiring_ts"));
            _tsResourceId = descrNode.GetString("ts_resource_id", "");
        }

        // PORTED_RVA: 0x5daca40
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            IResource tsResource = stack.BehavioursData[_tsResourceId];
            if (tsResource.GetAmount() <= 0.0)
            {
                tsResource.SetAmount(ExpiringTs.Generate(entity.Context.Player, entity.Context.Arguments));
            }
        }

        // PORTED_RVA: 0x5dacd64
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
            double now = context.TsNow.Now;
            if (now >= stack.BehavioursData[_tsResourceId].GetAmount())
            {
                inventoryCell.Clear();
            }
        }

        // PORTED_RVA: 0x5dacfb4
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
        }
    }
}
