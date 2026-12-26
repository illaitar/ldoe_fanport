// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.PetWorkbenchReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public sealed class PetWorkbenchReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x4d817bc
        public PetWorkbenchReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d817c0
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
            if (checkPrice && !_price.Check(player, args, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x4d819c8
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplaceInventory(building, newBuilding);
                newBuilding.GetProperty<PetWorkbench>("workbench").RecountConsumption(player);
                _reward.Award(player, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_workbench", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }

        // PORTED_RVA: 0x4d81aec
        protected override async IAwaiter<IEither<IValue, IFurnitureBuilding>> ReplaceBuildingWithNewOne(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IFurnitureBuildingDescription nextDescription = GetBuildingDescription(_nextBuildingId, player.Context.References);
            IServerBuildCommandContext buildContext = ServerBuildCommandContext.GetUpgradeBuildingContext(building.Description.Id, building.Guid, building.X, building.Y);
            (IEither<IValue, IValue> response, bool _) = await building.Description.ServerBuildingAdapter.UpgradeOnServer(player.Context, buildContext);
            if (response.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(response.AsLeft);
            }
            if (!isFree)
            {
                _ = building.Description.Id;
                _price.Pay(player, player.Context.Arguments, 1);
            }
            PetWorkbench oldPetWorkbench = building.GetProperty<PetWorkbench>("workbench");
            double feedValue = oldPetWorkbench.FeedValue;
            oldPetWorkbench.SetFeedValue(0.0);
            oldPetWorkbench.Detach();
            IEither<IValue, IFurnitureBuilding> replaceResult = builderModel.ReplaceClientFurniture((IFurnitureBuilding)building, nextDescription, player);
            if (replaceResult.IsRight)
            {
                replaceResult.AsRight.GetProperty<PetWorkbench>("workbench").SetFeedValue(feedValue);
            }
            return replaceResult;
        }

        // PORTED_RVA: 0x4d81c14
        private static void ReplaceInventory(IBuilding oldBuilding, IFurnitureBuilding newBuilding)
        {
            IWorkbench oldWorkbench = oldBuilding.GetProperty<IWorkbench>("workbench");
            IWorkbench newWorkbench = newBuilding.GetProperty<IWorkbench>("workbench");
            newWorkbench.InputInventories.CopyStacks(oldWorkbench.InputInventories);
            newWorkbench.OutputInventories.CopyStacks(oldWorkbench.OutputInventories);
        }
    }
}
