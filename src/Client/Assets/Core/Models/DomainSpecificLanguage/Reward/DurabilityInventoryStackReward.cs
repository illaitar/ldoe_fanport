// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DurabilityInventoryStackReward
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
    public class DurabilityInventoryStackReward : Reward, IStackReward, IReward, ITyped
    {
        protected readonly IAmount _durability;
        protected readonly string _inventory;
        protected readonly bool _isDurabilityNormalized;

        // PORTED_RVA: 0x46e71b8
        public string Stack { get; }

        // PORTED_RVA: 0x46e71c0
        public DurabilityInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Stack = descrNode.GetString("stack", "");
            _durability = BuildTyped<IAmount>(descrNode.GetValue("durability", 0));
            _inventory = descrNode.GetString("inventory", "inventories");
            _isDurabilityNormalized = descrNode.GetBool("is_durability_normalized");
        }

        // PORTED_RVA: 0x46e73c4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IDurabilityInventoryStack stack = CreateStack(entity, arguments);
            GetInventories(entity, arguments).Add(stack);
            return new LimitedInventoryStackRewardResult(Type, stack.Id, 1, 0);
        }

        // PORTED_RVA: 0x46e7574
        public IDurabilityInventoryStack CreateStack(IEntity entity, IArguments arguments = null)
        {
            InventoryStackDescription description = entity.Context.References.InventoryStacks[Stack];
            IDurabilityInventoryStack stack = (IDurabilityInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(description.Type, Stack, description, EmptyRaw.Default);
            if (_isDurabilityNormalized)
            {
                stack.SetDurability((int)(_durability.Generate(entity, arguments) * stack.Durability));
            }
            else
            {
                stack.ChangeDurability((int)_durability.Generate(entity, arguments) - stack.Durability);
            }
            stack.SetAdditionalData(AdditionalData);
            return stack;
        }

        // PORTED_RVA: 0x46e7b60
        protected virtual IInventories GetInventories(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<CharacterModel>("character").Get<IInventories>(_inventory);
        }

        // PORTED_RVA: 0x46e7c60
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(Stack))
            {
                logFunc(this, "stack field is empty");
                return false;
            }
            if (!references.InventoryStacks.ContainsKey(Stack))
            {
                logFunc(this, "Stack " + Stack + " doesn't exist");
                return false;
            }
            return true;
        }
    }
}
