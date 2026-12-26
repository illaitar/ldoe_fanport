// PORTED_CLASS: LdoeClient.Controllers.SyncBattleModels
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.EntityContext;
using LdoeClient.Controllers.Battle;
using LdoeClient.Models;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Builder;
using LdoeClient.Models.Contracts;
using LdoeClient.Models.HidingZoneGridModel;
using LdoeClient.Models.Metro;
using LdoeClient.Models.PvpChestOpenModel;
using Models.Builder;
using Models.BuilderFurnitureCollection;
using Models.BuilderFurnitures;
using Models.BuilderFurnituresCounters;
using Models.BuilderGrid;
using Models.BuilderWallsBuilder;
using Models.BuilderWallsRules;
using Models.Model.BuilderGradeDescription;
using Models.Model.BuilderLayerDescription;
using Models.Model.BuilderLimit;
using Models.Model.BuilderSettings;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Controllers
{
    public class SyncBattleModels : ISyncBattleModels
    {
        private readonly IBattleEntities _battleEntities;
        private readonly IEntitiesModel _entitiesModel;
        private readonly MetroEntranceModel _metroEntranceModel;
        private readonly ApartmentLikesModel _apartmentLikesModel;
        private readonly IEntityContext _battleEntityContext;
        private readonly INavGridModel _navGridModel;
        private readonly BuilderModel _builderModel;
        private readonly IBuilderFurnituresModel _builderFurnituresModel;
        private readonly IUserModel _userModel;
        private readonly ContractsModel _contractsModel;
        private readonly BuilderRoomsSkinModel _builderRoomsSkinModel;
        private readonly BaseHidingZoneGridModel _baseHidingZoneGridModel;
        private readonly PvpChestSetOpenModel _pvpChestSetOpenModel;
        private IBuilder _builder;
        private NavGridObstacleObserver _navGridObstacleObserver;
        private InboxTransferItemsObserver _inboxTransferItemsObserver;

        public IBuilderSkinsModel BuilderSkinsModel
        {
            // PORTED_RVA: 0x8a6b5cc
            get => _builderRoomsSkinModel;
        }

        public IBuilderRoomsSkinPredictionModel BuilderSkinsPredictionModel
        {
            // PORTED_RVA: 0x8a6b5d4
            get => _builderRoomsSkinModel;
        }

        public IBuilderFurnituresModel BuilderFurnituresModel
        {
            // PORTED_RVA: 0x8a6b5dc
            get => _builderFurnituresModel;
        }

        public IHidingZoneGridModel HidingZoneGridModel
        {
            // PORTED_RVA: 0x8a6b5e4
            get => _baseHidingZoneGridModel;
        }

        public IPvpChestOpenModel PvpChestOpenModel
        {
            // PORTED_RVA: 0x8a6b5ec
            get => _pvpChestSetOpenModel;
        }

        public IPvpChestSetOpenModel PvpChestSetOpenModel
        {
            // PORTED_RVA: 0x8a6b5f4
            get => _pvpChestSetOpenModel;
        }

        // PORTED_RVA: 0x8a690a4
        public SyncBattleModels(IBattleWorldModel worldModel, IBattleEntities battleEntities, IEntitiesModel entitiesModel, MetroEntranceModel metroEntranceModel, ApartmentLikesModel apartmentLikesModel, IEntityContext battleEntityContext, INavGridModel navGridModel, BuilderModel builderModel, IUserModel userModel, ContractsModel contractsModel, INow now, ITickModel tickModel)
        {
            _battleEntities = battleEntities;
            _entitiesModel = entitiesModel;
            _metroEntranceModel = metroEntranceModel;
            _apartmentLikesModel = apartmentLikesModel;
            _battleEntityContext = battleEntityContext;
            _navGridModel = navGridModel;
            _builderModel = builderModel;
            _builderFurnituresModel = new BuilderFurnituresModel();
            _userModel = userModel;
            _contractsModel = contractsModel;
            _builderRoomsSkinModel = new BuilderRoomsSkinModel(worldModel.Updater);
            _pvpChestSetOpenModel = new PvpChestSetOpenModel(worldModel.Characters, now);
            if (worldModel.SyncLocationModel.HidingZone == null)
            {
                _baseHidingZoneGridModel = new EmptyHidingZoneGridModel();
            }
            else
            {
                _baseHidingZoneGridModel = new HidingZoneGridModel(entitiesModel, now, tickModel, worldModel.SyncLocationModel.HidingZone);
            }
        }

        // PORTED_RVA: 0x8a69574
        public void AddListener()
        {
            _builderRoomsSkinModel.AddListeners();
            IBuilderSettingsDescription builderSettings = _battleEntities.ServerEntities.WorldModel.SyncLocationModel.BuilderSettings;
            IPlayerEntityModel player = _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
            _metroEntranceModel.InitBattle(player);
            if (player.IsApartmentOwner)
            {
                _apartmentLikesModel.InitBattle(_battleEntities.ServerEntities.WorldModel.ApartmentLikesField);
            }
            _battleEntities.ServerEntities.WorldModel.StallsModel.InitBattle(player);
            BuilderGridModel builderGridModel = null;
            if (builderSettings != null)
            {
                IReadOnlyCollection<IBuilderLayerDescription> builderLayers = _battleEntityContext.References.Get<IBuilderLayerDescription>("builder_layers");
                IBuilderGradeDescription grade = builderSettings.GetGrade(_battleEntities.ServerEntities.WorldModel.BuilderGrade.Value);
                BuilderGrid builderGrid = new BuilderGrid(builderSettings, _navGridModel.NavGridForModels, builderLayers);
                foreach (ValueTuple<int, int> cell in grade.BuilderCells)
                {
                    builderGrid.Unlock(cell.Item1, cell.Item2);
                }
                BuilderWallsRules wallsRules = new BuilderWallsRules(builderSettings);
                IBuilderWallsBuilder wallsBuilder = new BuilderWallsBuilder();
                wallsBuilder.InitializeWallsSettings(wallsRules, grade);
                wallsBuilder.Build(wallsRules);
                IModels<IBuilderLimit> builderLimits = _battleEntities.ServerEntities.WorldModel.BuilderLimits;
                BuilderFurnitureCollection furnitureCollection = new BuilderFurnitureCollection();
                BuilderFurnituresCounters furnituresCounters = new BuilderFurnituresCounters(builderLimits);
                IReadOnlyCollection<IFurnitureDescription> furnituresRef = _battleEntityContext.References.Get<IFurnitureDescription>("furniture");
                BuilderFurnitures builderFurnitures = new BuilderFurnitures(furnitureCollection, furnituresCounters, furnituresRef);
                _builder = new global::Models.Builder.Builder(builderGrid, wallsBuilder.GetResult(), builderFurnitures, builderSettings);
                if (player.IsApartmentOwner)
                {
                    _builder.SetFurniture(player.Updater.Entity.Get<IFurniture>("furniture"));
                }
                builderGridModel = new BuilderGridModel(_builder, _entitiesModel, builderLimits, _battleEntityContext.References.Get<IBuilderLayerDescription>("builder_layers"));
                _builderModel.Init(builderGridModel);
                _builderFurnituresModel.Init(builderFurnitures);
            }
            _navGridObstacleObserver = new NavGridObstacleObserver(_navGridModel, _entitiesModel, builderGridModel);
            _navGridObstacleObserver.AddListener();
            _navGridObstacleObserver.Init();
            _inboxTransferItemsObserver = new InboxTransferItemsObserver(_userModel.InboxTransferItems, player.Inventories.GetInventory("backpack"), player.InboxVersion);
            _inboxTransferItemsObserver.AddListener();
            _contractsModel.InitBattle(player.Updater);
            _baseHidingZoneGridModel.AddListeners();
        }

        // PORTED_RVA: 0x8a6af50
        public void RemoveListener()
        {
            _builderRoomsSkinModel.RemoveListeners();
            _metroEntranceModel.ClearBattle();
            _battleEntities.ServerEntities.WorldModel.StallsModel.ClearBattle();
            if (_entitiesModel.PlayerContainer.Server<IPlayerEntityModel>().IsApartmentOwner)
            {
                _apartmentLikesModel.ClearBattle();
            }
            _battleEntities.Clear();
            _entitiesModel.Clear();
            _navGridModel.Clear();
            _builderModel.Clear();
            _builderFurnituresModel.Clear();
            if (_navGridObstacleObserver != null)
            {
                _navGridObstacleObserver.Dispose();
                _navGridObstacleObserver.RemoveListener();
                _navGridObstacleObserver = null;
            }
            if (_inboxTransferItemsObserver != null)
            {
                _inboxTransferItemsObserver.RemoveListener();
                _inboxTransferItemsObserver = null;
            }
            _contractsModel.ClearBattle();
            if (_builder != null)
            {
                _builder.UnsetFurniture();
            }
            _baseHidingZoneGridModel.RemoveListeners();
        }
    }
}
