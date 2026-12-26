// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ImprovableFurnitureStackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ImprovableFurnitureStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly string _inventoriesFieldId;
        private readonly KeyValuePair<string, object>[] _additionalData;

        // PORTED_RVA: 0x46f7138
        public string Stack => _stack;

        // PORTED_RVA: 0x46f7140
        public ImprovableFurnitureStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", string.Empty);
            _inventoriesFieldId = descrNode.GetString("inventory", "inventories");
            _additionalData = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("additional_data"));
        }

        // PORTED_RVA: 0x46f7264
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ImprovableFurnitureInventoryStack stack = CreateStack();
            stack.SetAdditionalData(RawNodeSnapshot.BuildReadOnlyDictionary(_additionalData));
            IInventories inventories = entity.Get<CharacterModel>("character").Get<IInventories>(_inventoriesFieldId);
            stack.Level = arguments == null ? 0 : ((ImprovableContainerFurnitureBuilding)arguments.GetEntity("building")).Level;
            inventories.Add(stack);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f7584
        private ImprovableFurnitureInventoryStack CreateStack()
        {
            InventoryStackDescription description = References.Instance.InventoryStacks[_stack];
            return (ImprovableFurnitureInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
        }
    }
}
