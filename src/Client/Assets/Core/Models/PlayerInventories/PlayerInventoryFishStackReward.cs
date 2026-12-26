// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryFishStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryFishStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly IAmount _amount;
        private readonly string _inventory;

        // PORTED_RVA: 0x5c9dea8
        public string Stack => _stack;

        // PORTED_RVA: 0x5c9deb0
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x5c9deb8
        public PlayerInventoryFishStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _inventory = descrNode.GetString("inventory", "");
        }

        // PORTED_RVA: 0x5c9e078
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            FishInventoryStackDescription description = (FishInventoryStackDescription)References.Instance.InventoryStacks[_stack];
            FishInventoryStack stack = new FishInventoryStack(_stack, description, EmptyRaw.Default);
            stack.ChangeAmount((int)_amount.Generate(entity, arguments));
            stack.SetAdditionalData(AdditionalData);
            entity.Context.Player.PlayerInventories.Get(_inventory).Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
