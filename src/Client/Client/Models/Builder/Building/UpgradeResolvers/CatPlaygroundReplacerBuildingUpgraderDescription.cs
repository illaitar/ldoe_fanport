// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.CatPlaygroundReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public sealed class CatPlaygroundReplacerBuildingUpgraderDescription : FurnitureReplacerBuildingUpgraderDescription
    {
        private const string CatsAtHomeInventoryId = "cats_at_home";
        private readonly string _newInventoryDescriptionId;

        // PORTED_RVA: 0x4d7bc6c
        public CatPlaygroundReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
            _newInventoryDescriptionId = node.GetString("new_inventory_description_id", string.Empty);
        }

        // PORTED_RVA: 0x4d7c11c
        public override async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplacePlayerInventory((Player)player);
                _reward.Award(player, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_cat_playground", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }

        // PORTED_RVA: 0x4d7c240
        private void ReplacePlayerInventory(Player player)
        {
            if (player != null && player.PlayerInventories != null)
            {
                IInventories inventories = player.PlayerInventories.Get(CatsAtHomeInventoryId);
                InventoriesReplacer replacer = new InventoriesReplacer();
                if (player.Context != null)
                {
                    replacer.Run(inventories, player, _newInventoryDescriptionId, player.Context.References);
                }
            }
        }
    }
}
