// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.ResourceReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public sealed class ResourceReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x4d836b4
        public ResourceReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d836b8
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

        // PORTED_RVA: 0x4d838c0
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ResourceBuildingDescription oldDescription = (ResourceBuildingDescription)building.Description;
                ResourceBuildingDescription newDescription = (ResourceBuildingDescription)newBuilding.Description;
                IResourceCollection resources = player.Get<IResourceCollection>("resources");
                IResource oldResource = resources[oldDescription.ResourceId];
                IResource newResource = resources[newDescription.ResourceId];
                newResource.SetAmount(oldResource.GetAmount());
                _reward.Award(player, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_furniture", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }
    }
}
