// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerInventoryPetBoxReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerInventoryPetBoxReward : Reward
    {
        private readonly string _stack;
        private readonly string _inventory;

        // PORTED_RVA: 0x470a2d4
        public string StackId => _stack;

        // PORTED_RVA: 0x470a2dc
        public PlayerInventoryPetBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x470a3bc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InventoryStackDescription description = entity.Context.References.InventoryStacks[_stack];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Instance);
            entity.Context.Player.PlayerInventories.Get(_inventory).Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
