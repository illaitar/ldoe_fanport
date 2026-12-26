// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.WorkbenchReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public sealed class WorkbenchReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x4d848d0
        public WorkbenchReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d848d4
        public override ECheckBuilding CheckUpgradeAvailability(IBuilding building, IEntity player, IBuilderModel builderModel, IArguments args, bool checkPrice = true)
        {
            if (!_requirement.Check(player, args))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (!CheckFoundationForNextBuilding(building, player.Context.References, builderModel))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            if (GetWorkbench(building).Working)
            {
                return ECheckBuilding.ERROR_WORKBENCH_IS_WORKING;
            }
            if (checkPrice && !_price.Check(player, args, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x4d84c38
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplaceInventory(building, newBuilding);
                _reward.Award(player, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_workbench", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }

        // PORTED_RVA: 0x4d84d5c
        private static void ReplaceInventory(IBuilding oldBuilding, IFurnitureBuilding newBuilding)
        {
            IWorkbench oldWorkbench = GetWorkbench(oldBuilding);
            IWorkbench newWorkbench = newBuilding.GetProperty<IWorkbench>("workbench");
            newWorkbench.InputInventories.CopyStacks(oldWorkbench.InputInventories);
            newWorkbench.OutputInventories.CopyStacks(oldWorkbench.OutputInventories);
            if (newWorkbench is FuelWorkbench newFuelWorkbench && oldWorkbench is FuelWorkbench oldFuelWorkbench)
            {
                newFuelWorkbench.FuelInventories.CopyStacks(oldFuelWorkbench.FuelInventories);
            }
        }

        // PORTED_RVA: 0x4d84b68
        private static IWorkbench GetWorkbench(IBuilding building)
        {
            return building.GetProperty<IWorkbench>("workbench");
        }
    }
}
