// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.MultiWorkbenchReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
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
    public sealed class MultiWorkbenchReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x4d8005c
        public MultiWorkbenchReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d80060
        public override ECheckBuilding CheckUpgradeAvailability(IBuilding building, IEntity player, IBuilderModel builderModel, IArguments args, bool checkPrice = true)
        {
            if (!_requirement.Check(player, args))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (checkPrice && !_price.Check(player, args, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            if (!CheckFoundationForNextBuilding(building, player.Context.References, builderModel))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            MultiWorkbenchFurnitureBuilding multiBuilding = (MultiWorkbenchFurnitureBuilding)building;
            foreach (IWorkbench workbench in multiBuilding.Workbenches)
            {
                if (workbench.Working)
                {
                    return ECheckBuilding.ERROR_WORKBENCH_IS_WORKING;
                }
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x4d805a4
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplaceWorkbenches(building, newBuilding);
                _reward.Award(player, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_multi_workbench", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }

        // PORTED_RVA: 0x4d806c8
        private static void ReplaceWorkbenches(IBuilding oldBuilding, IFurnitureBuilding newBuilding)
        {
            if (!(oldBuilding is MultiWorkbenchFurnitureBuilding oldMultiBuilding) || !(newBuilding is MultiWorkbenchFurnitureBuilding newMultiBuilding))
            {
                return;
            }
            int count = Math.Min(oldMultiBuilding.Workbenches.Count, newMultiBuilding.Workbenches.Count);
            for (int i = 0; i < count; i++)
            {
                IWorkbench newWorkbench = newMultiBuilding.Workbenches[i];
                IWorkbench oldWorkbench = oldMultiBuilding.Workbenches[i];
                newWorkbench.InputInventories.CopyStacks(oldWorkbench.InputInventories);
                newWorkbench.OutputInventories.CopyStacks(oldWorkbench.OutputInventories);
                if (oldWorkbench is MultiCatHouseWorkbench oldCatWorkbench && newWorkbench is MultiCatHouseWorkbench newCatWorkbench)
                {
                    newCatWorkbench.SetCatIndex(oldCatWorkbench.CatIndex);
                    newCatWorkbench.SetCatCharacterId(oldCatWorkbench.CatCharacterId);
                    newCatWorkbench.SetPoints(oldCatWorkbench.Points);
                    newCatWorkbench.SetFoundRewards(oldCatWorkbench.FoundRewards);
                    foreach ((string resourceId, double amount) in oldCatWorkbench.PendingResources)
                    {
                        newCatWorkbench.AddPendingResource(resourceId, amount);
                    }
                }
            }
        }
    }
}
