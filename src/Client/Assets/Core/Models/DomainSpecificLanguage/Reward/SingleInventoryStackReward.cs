// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SingleInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SingleInventoryStackReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IStackReward, IReward, ITyped
    {
        protected readonly string _inventory;

        // PORTED_RVA: 0x472b598
        public string Stack { get; }

        // PORTED_RVA: 0x472b5a0
        public IAmount Amount { get; }

        // PORTED_RVA: 0x472b5a8
        public SingleInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Stack = descrNode.GetString("stack", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 1));
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x472b780
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            int count = (int)Amount.Generate(entity, arguments);
            for (int i = 0; i < count; i++)
            {
                inventories.Add(GetInventoryStack());
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x472b954
        protected IInventoryStack GetInventoryStack()
        {
            InventoryStackDescription description = References.Instance.InventoryStacks[Stack];
            return FactoryManager.Factory.Build<IInventoryStack>(description.Type, Stack, description, EmptyRaw.Default);
        }

        // PORTED_RVA: 0x472bb84
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<CharacterModel>("character").Get<IInventories>(_inventory);
        }

        // PORTED_RVA: 0x472bc84
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(Stack))
            {
                logFunc(this, "stack field is empty");
                return false;
            }

            if (references.InventoryStacks.ContainsKey(Stack))
            {
                return true;
            }

            logFunc(this, "Stack " + Stack + " doesn't exist");
            return false;
        }
    }
}
