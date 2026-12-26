// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.FurnitureReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using UnityEngine;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public class FurnitureReplacerBuildingUpgraderDescription : TypedDescription, IBuildingUpgraderDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        protected readonly IRequirement _requirement;
        protected readonly IPrice _price;
        protected readonly IReward _reward;
        protected readonly string _nextBuildingId;

        public string UpgradeShopPackId
        {
            // PORTED_RVA: 0x4d7e12c
            get;
        }

        public string NextBuildingId
        {
            // PORTED_RVA: 0x4d7e134
            get => _nextBuildingId;
        }

        // PORTED_RVA: 0x4d7bd08
        public FurnitureReplacerBuildingUpgraderDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
            IDictionary<string, object> reqNode = node.TryGetNode("requirement");
            IDictionary<string, object> priceNode = node.TryGetNode("price");
            IDictionary<string, object> rewardNode = node.TryGetNode("reward");
            _requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), new object[] { reqNode });
            _price = FactoryManager.Factory.Build<IPrice>(priceNode.GetString("type", string.Empty), new object[] { priceNode });
            _reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), new object[] { rewardNode });
            _nextBuildingId = node.GetString("next_building_id", string.Empty);
            UpgradeShopPackId = node.GetString("upgrade_shop_pack_id", string.Empty);
        }

        // PORTED_RVA: 0x4d7e13c
        public virtual ECheckBuilding CheckUpgradeAvailability(IBuilding building, IEntity player, IBuilderModel builderModel, IArguments args, bool checkPrice = true)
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

        // PORTED_RVA: 0x4d7e344
        public virtual async IAwaiter<IEither<IValue, IBuilding>> Upgrade(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
        {
            IEither<IValue, IFurnitureBuilding> result = await ReplaceBuildingWithNewOne(building, builderModel, player, isFree);
            if (!result.IsLeft)
            {
                IFurnitureBuilding newBuilding = result.AsRight;
                ReplaceInventory(building, newBuilding);
                _reward.Award(newBuilding, player.Context.Arguments);
                builderModel.BuilderEventsDispatcher.CallBuildingUpgraded(building, newBuilding);
                player.Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_furniture", _nextBuildingId, 1, string.Empty);
            }
            return result;
        }

        // PORTED_RVA: 0x4d7e468
        private static void ReplaceInventory(IBuilding oldBuilding, IFurnitureBuilding newBuilding)
        {
            IInventories oldInventories = oldBuilding.GetProperty<IInventories>("inventories");
            IInventories newInventories = newBuilding.GetProperty<IInventories>("inventories");
            newInventories.CopyStacks(oldInventories);
        }

        // PORTED_RVA: 0x4d7d370
        protected bool CheckFoundationForNextBuilding(IBuilding building, Client.Models.References.References references, IBuilderModel builderModel)
        {
            IFurnitureBuildingDescription nextDescription = GetBuildingDescription(_nextBuildingId, references);
            RectInt rect = nextDescription.CalcNecessaryPlace(building.X, building.Y, building.RotationIndex);
            return builderModel.CheckFurnitureRectFoundationLevel(rect, nextDescription);
        }

        // PORTED_RVA: 0x4d7e634
        protected virtual async IAwaiter<IEither<IValue, IFurnitureBuilding>> ReplaceBuildingWithNewOne(IBuilding building, IBuilderModel builderModel, IEntity player, bool isFree = false)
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
            return builderModel.ReplaceClientFurniture((IFurnitureBuilding)building, nextDescription, player);
        }

        // PORTED_RVA: 0x4d7e75c
        public IPrice GetUpgradePrice(string buildingId)
        {
            return _price;
        }

        // PORTED_RVA: 0x4d7e764
        public string GetContentViewId(IEntity player)
        {
            return GetBuildingDescription(_nextBuildingId, player.Context.References).Id;
        }

        // PORTED_RVA: 0x4d7e5d8
        public static IFurnitureBuildingDescription GetBuildingDescription(string id, Client.Models.References.References references)
        {
            return references.BuilderFurnitures[id];
        }
    }
}
