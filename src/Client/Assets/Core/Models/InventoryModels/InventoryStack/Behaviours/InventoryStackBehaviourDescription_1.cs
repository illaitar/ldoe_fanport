// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.InventoryStackBehaviourDescription`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources.Description;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public abstract class InventoryStackBehaviourDescription<TStack> : TypedDescription, IInventoryStackBehaviourDescription, ITypedDescription, IDescription, IIdentified, ITyped
        where TStack : IInventoryStack
    {
        private EntityContext _context;
        private readonly IReward _startReward;
        private readonly IReward _stopReward;

        // PORTED_RVA: 0x6df1d2c
        public Descriptions<IResourceDescription> Resources { get; }

        // PORTED_RVA: 0x6df1d34
        protected InventoryStackBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resources = CreateTypedDescriptions<IResourceDescription>(descrNode.TryGetNode("resources"));
            IDictionary<string, object> startRewardNode = descrNode.TryGetNode("start_reward");
            _startReward = FactoryManager.Instance.Build<IReward>(startRewardNode.GetString("type", ""), startRewardNode);
            IDictionary<string, object> stopRewardNode = descrNode.TryGetNode("stop_reward");
            _stopReward = FactoryManager.Instance.Build<IReward>(stopRewardNode.GetString("type", ""), stopRewardNode);
        }

        protected abstract void OnInit(IEntity entity, IInventoryStack stack);

        // PORTED_RVA: 0x6df2010
        public void Init(EntityContext context, IEntity owner, IInventoryStack stack)
        {
            _context = context;
            IEntity target = owner ?? _context.Player;
            _startReward.Award(target, context.Arguments);
            OnInit(target, stack);
        }

        // PORTED_RVA: 0x6df2128
        public void Update(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
            OnUpdate(context, inventoryCell, (TStack)stack, deltaTime);
        }

        // PORTED_RVA: 0x6df21c4
        public void Dispose(IEntity entity, IInventoryStack stack)
        {
            IEntity target = entity ?? _context.Player;
            _stopReward.Award(target, target.Context.Arguments);
            OnDispose(target, stack);
        }

        protected abstract void OnDispose(IEntity entity, IInventoryStack stack);
        protected abstract void OnUpdate(EntityContext context, IInventoryCell inventoryCell, TStack stack, double deltaTime);
    }
}
