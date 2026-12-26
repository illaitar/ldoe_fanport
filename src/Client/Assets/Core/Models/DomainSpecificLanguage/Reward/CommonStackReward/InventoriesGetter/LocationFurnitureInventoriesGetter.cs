// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.LocationFurnitureInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class LocationFurnitureInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _location;
        private readonly bool _includeContainers;
        private readonly bool _includeWorkbenches;
        private readonly bool _includeDummy;

        // PORTED_RVA: 0x4745e48
        public LocationFurnitureInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _location = descrNode.GetString("location", "");
            _includeContainers = descrNode.GetBool("include_containers", true);
            _includeWorkbenches = descrNode.GetBool("include_workbenches", false);
            _includeDummy = descrNode.GetBool("include_dummy", false);
        }

        // PORTED_RVA: 0x4745f90
        // PORTED_RVA: 0x4746110
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(_location, out LocationModel location))
            {
                yield break;
            }
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures)
            {
                if (_includeContainers && furniture is IContainerFurnitureBuilding container)
                {
                    yield return CommonInventoriesContext.BuildLocationContainerFurnitureInventoriesContext(entity.Context, container.Inventories, container);
                }
                else if (_includeWorkbenches && furniture is WorkbenchFurnitureBuilding workbench)
                {
                    foreach (IInventories inventories in workbench.Workbench.AllInventories)
                    {
                        yield return CommonInventoriesContext.BuildLocationWorkbenchFurnitureInventoriesContext(workbench, inventories, entity.Context.Player);
                    }
                }
                else if (_includeDummy && furniture is DummyBuilding dummy)
                {
                    yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Dummy, dummy.Inventories, entity.Context.Player);
                }
            }
        }
    }
}
