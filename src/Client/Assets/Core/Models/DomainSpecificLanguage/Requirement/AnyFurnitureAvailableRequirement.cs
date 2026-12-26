// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.AnyFurnitureAvailableRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class AnyFurnitureAvailableRequirement : Requirement
    {
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly HashSet<string> _furnitureStackIds;
        private readonly Dictionary<string, string> _overridenFurnitureIdsByStack;
        private readonly string _furnitureLocationId;
        private readonly IAmount _maxFurnitureCountOnLocation;
        private readonly Dictionary<string, bool> _furnituresAvailableOnLocation;

        // PORTED_RVA: 0x474d59c
        public AnyFurnitureAvailableRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventoriesGetter = BuildTyped<IInventoriesGetter>(descrNode.GetNode("inventories_getter"));
            _furnitureStackIds = descrNode.GetHashSetString("furniture_stack_ids");
            _overridenFurnitureIdsByStack = descrNode.GetDictionaryStringString("overriden_furniture_ids_by_stack");
            _furnitureLocationId = descrNode.GetString("furniture_location_id", "home");
            _maxFurnitureCountOnLocation = Description.Description.BuildTypedDescription<IAmount>(descrNode.GetValue("max_furniture_count_on_location", 1));
            _furnituresAvailableOnLocation = _furnitureStackIds.ToDictionary(stackId => stackId, _ => false);
        }

        // PORTED_RVA: 0x474d984
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(_furnitureLocationId, out LocationModel location))
            {
                return false;
            }
            CharacterModel character = entity.Context.Player.Character;
            int availableCount = 0;
            foreach (string stackId in _furnitureStackIds)
            {
                string furnitureId = _overridenFurnitureIdsByStack.GetValueOrDefault(stackId, stackId);
                IFurnitureBuildingDescription furnitureDescription = entity.Context.References.BuilderFurnitures[furnitureId];
                int count = location.BuilderModel.Furnitures.CountFurniture(furnitureDescription);
                bool available = count < _maxFurnitureCountOnLocation.Generate(character, arguments);
                _furnituresAvailableOnLocation[stackId] = available;
                if (available)
                {
                    availableCount++;
                }
            }
            if (availableCount == 0)
            {
                return false;
            }
            foreach (CommonInventoriesContext inventoriesContext in _inventoriesGetter.GetInventories(character))
            {
                foreach (InventoryStackContext stackContext in inventoriesContext.GetStacks())
                {
                    string stackId = stackContext.StackId;
                    if (_furnitureStackIds.Contains(stackId) && _furnituresAvailableOnLocation.TryGetValue(stackId, out bool isAvailable) && isAvailable)
                    {
                        availableCount--;
                        if (availableCount == 0)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}
