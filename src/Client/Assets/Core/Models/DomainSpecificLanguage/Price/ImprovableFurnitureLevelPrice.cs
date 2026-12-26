// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ImprovableFurnitureLevelPrice
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ImprovableFurnitureLevelPrice : Price, IInventoryStacksPrice, IPrice, ITyped
    {
        private readonly IDictionary<string, IntPrivate> _stacks;
        private readonly IInventoriesGetter _inventoriesGetter;

        // PORTED_RVA: 0x4508ce8
        public string StackId { get; }

        // PORTED_RVA: 0x4508cf0
        public IEnumerable<KeyValuePair<string, IntPrivate>> Stacks => _stacks;

        // PORTED_RVA: 0x4508cf8
        public int StacksCount => 1;

        // PORTED_RVA: 0x4508d00
        public ImprovableFurnitureLevelPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            StackId = descrNode.GetString("stack_id");
            _stacks = new Dictionary<string, IntPrivate>
            {
                { StackId, new IntPrivate(1) }
            };
            _inventoriesGetter = BuildTyped<IInventoriesGetter>(descrNode.TryGetNode("inventories_getter"));
        }

        // PORTED_RVA: 0x4508ea4
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return GetCharacter(entity).Inventories.GetStackAmount(StackId) > 0;
        }

        // PORTED_RVA: 0x450903c
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IInventories inventories = GetCharacter(entity).Inventories;
            ImprovableFurnitureInventoryStack improvableFurnitureInventoryStack = inventories.GetStacksById<ImprovableFurnitureInventoryStack>(StackId).First();
            ((ImprovableContainerFurnitureBuilding)arguments.GetEntity("building")).Level = improvableFurnitureInventoryStack.Level;
            return new PaymentResult(inventories.RemoveStack(improvableFurnitureInventoryStack));
        }

        // PORTED_RVA: 0x4508f6c
        private CharacterModel GetCharacter(IEntity entity)
        {
            return entity.Get<CharacterModel>("character");
        }

        // PORTED_RVA: 0x45092a8
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return _inventoriesGetter.GetInventories(entity);
        }

        // PORTED_RVA: 0x4509350
        public bool InventoriesHasEnoughStack(IEnumerable<CommonInventoriesContext> inventories, string stackId, int stackAmount)
        {
            int num = 0;
            foreach (CommonInventoriesContext inventory in inventories)
            {
                num += inventory.Inventories.GetStackAmount(stackId);
                if (num >= stackAmount)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
