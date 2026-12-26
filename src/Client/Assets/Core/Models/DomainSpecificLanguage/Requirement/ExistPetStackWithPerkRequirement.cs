// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ExistPetStackWithPerkRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class ExistPetStackWithPerkRequirement : Requirement
    {
        private readonly HashSet<string> _locations;
        private readonly string _perk;

        // PORTED_RVA: 0x475cab4
        public ExistPetStackWithPerkRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _locations = descrNode.GetHashSetString("locations");
            _perk = descrNode.GetString("perk", "");
        }

        // PORTED_RVA: 0x475cb9c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            foreach (IInventories inventories in GetPetInventories(entity.Context))
            {
                foreach (IInventoryStack stack in inventories.Stacks)
                {
                    if (stack is PetInventoryStack petStack && petStack.ContainsPerk(_perk))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x475d24c
        private IEnumerable<IInventories> GetPetInventories(EntityContext context)
        {
            IEnumerable<LocationModel> locations = context.GlobalMap.ExistLocations;
            if (_locations.Count != 0)
            {
                locations = locations.Where(location => _locations.Contains(location.Description.Id));
            }
            foreach (LocationModel location in locations)
            {
                if (location.BuilderModel != null && location.BuilderModel.Furnitures.TypedBuildings.TryGetValue("workbench_dog_enclosure", out IList<IFurnitureBuilding> buildings))
                {
                    foreach (IFurnitureBuilding building in buildings)
                    {
                        yield return building.Get<PetWorkbench>("workbench").OutputInventories;
                    }
                }
            }
            yield return context.Player.PlayerInventories.Get("pets_walk_around");
            yield return context.Player.PlayerInventories.Get("pets_with_you");
        }
    }
}
