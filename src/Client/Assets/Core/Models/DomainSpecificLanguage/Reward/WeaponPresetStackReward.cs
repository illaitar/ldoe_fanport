// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WeaponPresetStackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class WeaponPresetStackReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly IAmount _durability;

        public string Stack
        {
            // PORTED_RVA: 0x4737560
            get => _stack;
        }

        // PORTED_RVA: 0x4737568
        public WeaponPresetStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", string.Empty);
            _durability = BuildTyped<IAmount>(descrNode.GetValue("durability", 0));
        }

        // PORTED_RVA: 0x47376f0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InventoryStackDescription description = References.Instance.InventoryStacks[_stack];
            WeaponInventoryStack stack = (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
            int targetDurability = (int)_durability.Generate(entity, arguments);
            stack.ChangeDurability(targetDurability - stack.Durability);
            stack.SetAdditionalData(AdditionalData);
            Player player = (Player)entity;
            player.WeaponModPresets.ApplyPreset(stack);
            player.Character.Inventories.Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
