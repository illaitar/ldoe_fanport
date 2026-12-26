// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.ChestReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public class ChestReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x4d7d164
        public ChestReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4d7d168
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

        // PORTED_RVA: 0x4d7d600
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplaceInventory(building, newBuilding);
                TryReplaceColor(building, newBuilding);
                _reward.Award(newBuilding, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_chest", _nextBuildingId, 1, "upgrade");
            }
            return result;
        }

        // PORTED_RVA: 0x4d7d724
        protected virtual void ReplaceInventory(IBuilding oldBuilding, IFurnitureBuilding newBuilding)
        {
            IInventories oldInventories = oldBuilding.GetProperty<IInventories>("inventories");
            IInventories newInventories = newBuilding.GetProperty<IInventories>("inventories");
            newInventories.CopyStacks(oldInventories);
        }

        // PORTED_RVA: 0x4d7d894
        private static void TryReplaceColor(IBuilding oldBuilding, IFurnitureBuilding nextBuilding)
        {
            if (oldBuilding is IContainerFurnitureBuilding oldContainer && nextBuilding is IContainerFurnitureBuilding nextContainer)
            {
                nextContainer.MigrateColorFromBuilding(oldContainer);
            }
        }
    }
}
