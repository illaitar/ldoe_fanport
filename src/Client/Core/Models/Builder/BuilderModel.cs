// PORTED_CLASS: Core.Models.Builder.BuilderModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.BuilderInitializers;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Builder.BuildingCollections.FurnitureBuildings;
using Assets.Core.Models.Builder.BuildingCollections.GradableBuildings;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.FurnitureInitializer;
using Assets.Core.Models.Model;
using Assets.Core.Models.Placement;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Client.Models.Builder;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using LdoeClient.Location;
using Models.Model.PrimitiveBuilder.Descriptions;
using UnityEngine;
using UnityEngine.Pool;
using RectInt = UnityEngine.RectInt;

namespace Core.Models.Builder
{
    public class BuilderModel : IBuilderModel, IModel, ISerializableObject, IPlacementGrid
    {
        private readonly EntityContext _entityContext;
        private Arguments _commonArguments = new Arguments();
        private readonly List<(IGradableBuilding building, BuildingsInitializerAddRule addRule, int startGradeIndex)> _pendingFoundations;
        private readonly List<(IGradableBuilding building, BuildingsInitializerAddRule addRule, int startGradeIndex)> _pendingWalls;
        private readonly List<(IFurnitureBuilding building, BuildingsInitializerAddRule addRule)> _pendingFurnitures;
        private readonly List<(IFurnitureBuilding building, BuildingsInitializerAddRule addRule)> _pendingWallDecors;
        private readonly IBuilderGridDescription _gridDescription;
        private readonly PlacementRunner _placementRunner = new PlacementRunner();
        private readonly HashSet<(int x, int y)> _unlockedCells;
        private readonly HashSet<(int x, int z)> _reservedPlacementCells = new HashSet<(int x, int z)>();
        private readonly Dictionary<(int x, int z), string> _existingDragBoxCells = new Dictionary<(int x, int z), string>();
        private readonly HashSet<string> _spawnScenariosDone;
        private readonly HashSet<int> _firstWindowOpenedTiers;
        private IBuilderDamageSnapshot _damageSnapshot = EmptyBuilderDamageSnapshot.Instance;

        public event AddGradeBuildingHandler OnAddGradeBuilding;
        public event RemoveGradeBuildingHandler OnRemoveGradeBuilding;
        public event AddFurnitureHandler OnAddFurniture;
        public event RemoveFurnitureHandler OnRemoveFurniture;
        public event AddFurnitureHandler OnAddWallDecor;
        public event RemoveFurnitureHandler OnRemoveWallDecor;
        public event Action<IFurnitureBuilding> OnAddFurnitureBuilding;
        public event Action<IFurnitureBuilding> OnRemoveFurnitureBuilding;
        public event Action<IFurnitureBuilding> OnAddWallDecorBuilding;
        public event Action<IFurnitureBuilding> OnRemoveWallDecorBuilding;
        public event Action<IFurnitureBuilding, int, int, int, int> OnTranslateFurnitureBuilding;
        public event Action<IFurnitureBuilding, int, int, int, int> OnTranslateWallDecorBuilding;
        public event Action<IGradeDescription> OnAddGradeBuildingWithDescription;
        public event Action<IGradeDescription> OnRemoveGradeBuildingWithDescription;
        public event Action<int, int> OnCellUnlocked;

        // PORTED_RVA: 0x570ea10
        public bool IsSerializable => true;

        public IGradableBuildingsCollection Foundations { get; }
        public IGradableBuildingsCollection Walls { get; }
        public IFurnitureBuildings Furnitures { get; }
        public IFurnitureBuildings WallDecors { get; }
        public IBuilderGridModel FoundationGrid { get; }
        public IBuilderGridModel WallGrid { get; }
        public IBuilderGridModel FurnitureGrid { get; }
        public IBuilderGridModel WallDecorGrid { get; }

        // PORTED_RVA: 0x570fca8
        public IBuilderGridDescription ResolvedGrid => _gridDescription;

        public BuilderDescription Description { get; }
        public BuilderEventsDispatcher BuilderEventsDispatcher { get; }

        // PORTED_RVA: 0x5722380
        public bool HasLockMechanism => _gridDescription.HasLockMechanism;

        // PORTED_RVA: 0x570fe20
        public BuilderModel(BuilderDescription description, int sizeX, int sizeY, IEntity player, ITsNow tsNow, IDictionary<string, object> initNode)
        {
            _entityContext = player.Context;
            Description = description;
            BuilderEventsDispatcher = new BuilderEventsDispatcher();

            FoundationGrid = FactoryManager.Factory.Build<IBuilderGridModel>(Description.BuilderGridType, sizeX, sizeY);
            WallGrid = FactoryManager.Factory.Build<IBuilderGridModel>(Description.BuilderGridType, sizeX * 2 + 1, sizeY * 2 + 1);
            FurnitureGrid = FactoryManager.Factory.Build<IBuilderGridModel>(Description.BuilderGridType, sizeX, sizeY);
            WallDecorGrid = FactoryManager.Factory.Build<IBuilderGridModel>(Description.BuilderGridType, sizeX * 2 + 1, sizeY * 2 + 1);

            var foundationsNode = initNode.TryGetNode("foundaments");
            var foundationsInitializer = (IGradableBuildingsInitializer)Description.BuildingsInitializers[BuildingType.Foundation]
                .BuildInitializer(new BuildingsInitializerContext(Description.Id, _entityContext, BuildingType.Foundation, foundationsNode));
            Foundations = new GradableBuildingsCollectionCollection(_entityContext, foundationsInitializer);
            Foundations.FillGrid(FoundationGrid);

            var wallsNode = initNode.TryGetNode("walls");
            var wallsInitializer = (IGradableBuildingsInitializer)Description.BuildingsInitializers[BuildingType.Wall]
                .BuildInitializer(new BuildingsInitializerContext(Description.Id, _entityContext, BuildingType.Wall, wallsNode));
            Walls = new GradableBuildingsCollectionCollection(_entityContext, wallsInitializer);
            Walls.FillGrid(WallGrid);

            var furnituresNode = initNode.TryGetNode("furnitures");
            var furnituresInitializer = (IFurnitureBuildingsInitializer)Description.BuildingsInitializers[BuildingType.Furniture]
                .BuildInitializer(new BuildingsInitializerContext(Description.Id, _entityContext, BuildingType.Furniture, furnituresNode));
            Furnitures = new FurnitureBuildings(_entityContext, furnituresInitializer, tsNow);
            Furnitures.FillGrid(FurnitureGrid);

            var wallDecorsNode = initNode.TryGetNode("wall_decors");
            var wallDecorsInitializer = (IFurnitureBuildingsInitializer)Description.BuildingsInitializers[BuildingType.WallDecor]
                .BuildInitializer(new BuildingsInitializerContext(Description.Id, _entityContext, BuildingType.WallDecor, wallDecorsNode));
            WallDecors = new FurnitureBuildings(_entityContext, wallDecorsInitializer, tsNow);
            WallDecors.FillGrid(WallDecorGrid);

            _pendingFoundations = foundationsInitializer.GetBuildings()
                .Where(item => item.Item2 == BuildingsInitializerAddRule.NewItem || item.Item2 == BuildingsInitializerAddRule.MissingGrade)
                .ToList();
            _pendingWalls = wallsInitializer.GetBuildings()
                .Where(item => item.Item2 == BuildingsInitializerAddRule.NewItem || item.Item2 == BuildingsInitializerAddRule.MissingGrade)
                .ToList();
            _pendingFurnitures = furnituresInitializer.GetBuildings()
                .Where(item => item.Item2 == BuildingsInitializerAddRule.NewItem)
                .ToList();
            _pendingWallDecors = wallDecorsInitializer.GetBuildings()
                .Where(item => item.Item2 == BuildingsInitializerAddRule.NewItem)
                .ToList();

            var references = _entityContext.References;
            var gridId = initNode.GetString("grid_id");
            IBuilderGridDescription gridDescription;
            if (!string.IsNullOrEmpty(gridId) && references.BuilderGrids.ContainsKey(gridId))
            {
                gridDescription = references.BuilderGrids[gridId];
            }
            else if (!string.IsNullOrEmpty(description.BuilderGridId))
            {
                gridDescription = references.BuilderGrids[description.BuilderGridId];
            }
            else
            {
                gridDescription = SimpleBuilderGridDescription.Fallback;
            }

            _gridDescription = gridDescription.Resolve(player);
            _unlockedCells = new HashSet<(int x, int y)>(_gridDescription.DefaultUnlockedCells);

            if (_gridDescription.HasLockMechanism)
            {
                var unlockedCellsNode = initNode.GetObjectList("unlocked_cells");
                for (int i = 0; i < unlockedCellsNode.Count; i++)
                {
                    var cellCoords = unlockedCellsNode.GetIntList(i);
                    if (cellCoords.Count > 1)
                    {
                        _unlockedCells.Add((cellCoords[0], cellCoords[1]));
                    }
                }
            }

            _spawnScenariosDone = new HashSet<string>(initNode.GetStringList("spawn_scenarios_done"));
            _firstWindowOpenedTiers = new HashSet<int>(initNode.GetIntList("first_window_opened_tiers"));
            _damageSnapshot = BuilderDamageSnapshot.Parse(initNode);

            foundationsInitializer.Clear();
            wallsInitializer.Clear();
            furnituresInitializer.Clear();
            wallDecorsInitializer.Clear();
        }

        // PORTED_RVA: 0x57119f8
        public void PreparePendingBuildings()
        {
            AddNewFoundations(_pendingFoundations);
            AddNewWalls(_pendingWalls);
            AddNewFurnitures(_pendingFurnitures);
            AddNewWallDecor(_pendingWallDecors);

            _pendingFoundations.Clear();
            _pendingWalls.Clear();
            _pendingFurnitures.Clear();
            _pendingWallDecors.Clear();
        }

        // PORTED_RVA: 0x5711b28
        private void AddNewFoundations(IEnumerable<(IGradableBuilding building, BuildingsInitializerAddRule addRule, int startGradeIndex)> foundations)
        {
            foreach (var (building, addRule, startGradeIndex) in foundations)
            {
                if (addRule == BuildingsInitializerAddRule.NewItem)
                {
                    var index = Foundations.AddItem(building);
                    AwardMissingGrades(building, 0, building.GradeIndex - 1);
                    OnFoundationBuilt(_entityContext.Player, building.X, building.Y, false, true, building, index);
                }
                else if (addRule == BuildingsInitializerAddRule.MissingGrade)
                {
                    AwardMissingGrades(building, startGradeIndex, building.GradeIndex);
                }
            }
        }

        // PORTED_RVA: 0x57134f0
        private void AwardMissingGrades(IGradableBuilding building, int startGradeIndex, int endGradeIndex)
        {
            for (int i = startGradeIndex; i <= endGradeIndex; i++)
            {
                building.GradableBuildingDescription.Grades[i].BuildReward.Award(_entityContext.Player, null);
            }
        }

        // PORTED_RVA: 0x57120b0
        private void AddNewWalls(IEnumerable<(IGradableBuilding building, BuildingsInitializerAddRule addRule, int startGradeIndex)> walls)
        {
            foreach (var (building, addRule, startGradeIndex) in walls)
            {
                if (addRule == BuildingsInitializerAddRule.NewItem)
                {
                    var index = Walls.AddItem(building);
                    AwardMissingGrades(building, 0, building.GradeIndex - 1);
                    OnWallBuilt(_entityContext.Player, building.X, building.Y, false, building, index, true);
                }
                else if (addRule == BuildingsInitializerAddRule.MissingGrade)
                {
                    AwardMissingGrades(building, startGradeIndex, building.GradeIndex);
                }
            }
        }

        // PORTED_RVA: 0x5712638
        private void AddNewFurnitures(IEnumerable<(IFurnitureBuilding building, BuildingsInitializerAddRule addRule)> furnitures)
        {
            foreach (var (building, addRule) in furnitures)
            {
                if (addRule == BuildingsInitializerAddRule.NewItem)
                {
                    var index = Furnitures.AddItem(building);
                    OnFurnitureBuilt(_entityContext.Player, _entityContext.Location, building.X, building.Y, building.RotationIndex, false, building, index, true);
                }
            }
        }

        // PORTED_RVA: 0x5712b38
        private void AddNewWallDecor(IEnumerable<(IFurnitureBuilding building, BuildingsInitializerAddRule addRule)> wallDecors)
        {
            foreach (var (building, addRule) in wallDecors)
            {
                if (addRule == BuildingsInitializerAddRule.NewItem)
                {
                    var index = WallDecors.AddItem(building);
                    building.CreationInit();
                    var arguments = new Arguments();
                    arguments.AddEntity("building", building);
                    arguments.AddEntity("location", _entityContext.Location);
                    arguments.AddEntity("player", _entityContext.Player);
                    building.FurnitureDescription.BuildReward.Award(_entityContext.Player, arguments);
                    WallDecorGrid.SetItem(building.X, building.Y, new IndexedItem(building.FurnitureDescription.Id, index));
                    building.BuildingCommunications.SetToDefault();
                    OnAddWallDecorBuilding?.Invoke(building);
                }
            }
        }

        // PORTED_RVA: 0x5714b48
        public void UpdateBrokenBuildings(Player player, LocationModel location)
        {
            var arguments = new Arguments();
            arguments.AddEntity("player", player);
            arguments.AddEntity("location", location);
            var buildings = new List<IBuilding>(IterateBuildings());
            for (int i = 0; i < buildings.Count; i++)
            {
                var building = buildings[i];
                if (building.IsBroken)
                {
                    building.Description.BrokeReward.Award(building, arguments);
                    var currentLocation = _entityContext.Location;
                    if (currentLocation != null && !currentLocation.IsRadioDefenceActive)
                    {
                        _entityContext.AnalyticsManager.DestroyBuilding(building.Description.Id, true);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5715018
        public void Attach()
        {
            Furnitures.Attach();
            WallDecors.Attach();
        }

        // PORTED_RVA: 0x5715120
        public void Detach()
        {
            Furnitures.Detach();
            WallDecors.Detach();
        }

        // PORTED_RVA: 0x5714fa4
        public IEnumerable<IBuilding> IterateBuildings()
        {
            foreach (var foundation in Foundations.Values)
            {
                yield return foundation;
            }
            foreach (var wall in Walls.Values)
            {
                yield return wall;
            }
            foreach (var furniture in Furnitures.Values)
            {
                yield return furniture;
            }
            foreach (var wallDecor in WallDecors.Values)
            {
                yield return wallDecor;
            }
        }

        // PORTED_RVA: 0x5715228
        private Arguments PrepareArgumentsCoordinates(long x, long y)
        {
            _commonArguments.Clear();
            _commonArguments.AddEntity("player", _entityContext.Player);
            _commonArguments.AddEntity("character", _entityContext.Player.Character);
            _commonArguments.AddEntity("location", _entityContext.Location);
            _commonArguments.AddLong("x", x);
            _commonArguments.AddLong("y", y);
            return _commonArguments;
        }

        // PORTED_RVA: 0x5715398
        public ECheckBuilding CheckBuildFoundation(IEntity player, int x, int y, IGradableBuildingDescription foundationDescription, int grade)
        {
            var gradeDescription = foundationDescription.Grades[grade];
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (FoundationGrid[x, y].Item != null)
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (FurnitureGrid[x, y].Item != null)
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsCellDisabled(x, y))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsCellLocked(x, y))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!gradeDescription.BuildRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (!gradeDescription.InstantBuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x5715a14
        public async IAwaiter<IEither<IValue, (IBuilding, PaymentResult)>> BuildGradeFoundation(IEntity player, int x, int y, IGradableBuildingDescription foundamentDescription, int gradeIndex, bool sendEvent = false, bool ignoreBuildPrice = false)
        {
            var commandContext = ServerBuildCommandContext.GetBuildBuildingContext(foundamentDescription.Id, x, y, 0, gradeIndex);
            var (result, _) = await foundamentDescription.ServerBuildingAdapter.BuildOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, (IBuilding, PaymentResult)>(result.AsLeft);
            }
            var guid = result.AsRight.AsString();
            var index = Foundations.AddItem(guid, foundamentDescription, gradeIndex, false);
            var foundationModel = Foundations[index];
            foundationModel.SetPosition(x, y);
            var paymentResult = OnFoundationBuilt(player, x, y, sendEvent, ignoreBuildPrice, foundationModel, index);
            return new Right<IValue, (IBuilding, PaymentResult)>((foundationModel, paymentResult));
        }

        // PORTED_RVA: 0x57137d0
        private PaymentResult OnFoundationBuilt(IEntity player, int x, int y, bool sendEvent, bool ignoreBuildPrice, IGradableBuilding foundationModel, string index)
        {
            var currentGradeDescription = foundationModel.CurrentGradeDescription;
            var paymentResult = ignoreBuildPrice
                ? PaymentResult.EmptyResultInstance
                : currentGradeDescription.InstantBuildPrice.Pay(player, null, 1);
            currentGradeDescription.BuildReward.Award(player, null);
            FoundationGrid.SetItem(x, y, new IndexedItem(foundationModel.GradableBuildingDescription.Id, index));
            foundationModel.BuildingCommunications.SetToDefault();
            if (sendEvent)
            {
                OnAddGradeBuilding?.Invoke(foundationModel, x, y);
            }
            OnAddGradeBuildingWithDescription?.Invoke(currentGradeDescription);
            return paymentResult;
        }

        // PORTED_RVA: 0x5715b58
        public ECheckBuilding CheckRemoveFoundation(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetFoundationModel(x, y, out var foundation))
            {
                return ECheckBuilding.ERROR;
            }
            if (TryGetFurnitureModel(x, y, out _))
            {
                return ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION;
            }
            if (!foundation.Description.RemoveRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            for (int i = 0; i < 4; i++)
            {
                var (wallX, wallY) = FoundationToWallCoords(x, y, i);
                if (TryGetWallModel(wallX, wallY, out var wall) &&
                    RequiredFoundations(wallX, wallY, wall.CurrentGradeDescription).Count() == 1 &&
                    CheckRemoveWall(player, wallX, wallY) != ECheckBuilding.OK)
                {
                    return ECheckBuilding.ERROR_UNREMOVABLE_WALL_ON_FOUNDATION;
                }
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x57169d8
        public ECheckBuilding CheckPickUpFoundation(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetFoundationModel(x, y, out var foundation))
            {
                return ECheckBuilding.ERROR;
            }
            if (TryGetFurnitureModel(x, y, out _))
            {
                return ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION_PICK_UP;
            }
            if (!foundation.Description.RemoveRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (foundation.IsBroken)
            {
                return ECheckBuilding.ERROR_BROKEN;
            }
            if (!CanPlaceBuildingStack(player, foundation))
            {
                return ECheckBuilding.ERROR_NO_INVENTORY_PLACE;
            }
            for (int i = 0; i < 4; i++)
            {
                var (wallX, wallY) = FoundationToWallCoords(x, y, i);
                if (TryGetWallModel(wallX, wallY, out var wall) &&
                    IsOnlySupportingFoundation(foundation, wallX, wallY, wall.CurrentGradeDescription))
                {
                    return ECheckBuilding.ERROR_SUPPORTING_WALL_ON_FOUNDATION_PICK_UP;
                }
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571703c
        public async IAwaiter<IEither<IValue, IBuilding>> RemoveFoundation(int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var foundation = Foundations[FoundationGrid[x, y].Item.Index];
            return await RemoveFoundation(foundation, sendEvent, useFx);
        }

        // PORTED_RVA: 0x571713c
        public async IAwaiter<IEither<IValue, IBuilding>> RemoveFoundation(IGradableBuilding foundation, bool sendEvent = false, bool useFx = false)
        {
            for (int i = 0; i < 4; i++)
            {
                var (wallX, wallY) = FoundationToWallCoords(foundation.X, foundation.Y, i);
                if (TryGetWallModel(wallX, wallY, out var wall) &&
                    RequiredFoundations(wallX, wallY, wall.CurrentGradeDescription).All(requiredFoundation => requiredFoundation == foundation))
                {
                    var wallRemoveResult = await RemoveWall(wallX, wallY, true, false);
                    if (wallRemoveResult.IsLeft)
                    {
                        return wallRemoveResult;
                    }
                }
            }

            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(foundation.GradableBuildingDescription.Id, foundation.Guid, foundation.X, foundation.Y);
            var (result, _) = await foundation.GradableBuildingDescription.ServerBuildingAdapter.RemoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }

            var currentLocation = _entityContext.Location;
            if (currentLocation != null && !currentLocation.IsRadioDefenceActive)
            {
                _entityContext.AnalyticsManager.DestroyBuilding(foundation.CurrentGradeDescription.Id, false);
            }

            FoundationGrid.RemoveItem(foundation.X, foundation.Y);
            Foundations.RemoveItem(foundation.UId);
            if (sendEvent)
            {
                OnRemoveGradeBuilding?.Invoke(foundation, foundation.X, foundation.Y, useFx);
            }
            OnRemoveGradeBuildingWithDescription?.Invoke(foundation.CurrentGradeDescription);
            return new Right<IValue, IBuilding>(foundation);
        }

        // PORTED_RVA: 0x5717248
        public async IAwaiter<IEither<IValue, IBuilding>> PickUpFoundation(int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var foundation = Foundations[FoundationGrid[x, y].Item.Index];
            return await PickUpFoundation(foundation, sendEvent, useFx);
        }

        // PORTED_RVA: 0x5717348
        public async IAwaiter<IEither<IValue, IBuilding>> PickUpFoundation(IGradableBuilding foundation, bool sendEvent = false, bool useFx = false)
        {
            if (!CanPlaceBuildingStack(_entityContext.Player, foundation))
            {
                return new Left<IValue, IBuilding>(new StringValue("No inventory place for building stack"));
            }

            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(foundation.GradableBuildingDescription.Id, foundation.Guid, foundation.X, foundation.Y);
            var (result, _) = await foundation.GradableBuildingDescription.ServerBuildingAdapter.UnsetOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }

            AddBuildingStackToInventory(_entityContext.Player, foundation);
            _entityContext.AnalyticsManager.PickUpBuilding(foundation.CurrentGradeDescription.Id);
            FoundationGrid.RemoveItem(foundation.X, foundation.Y);
            Foundations.RemoveItem(foundation.UId);
            if (sendEvent)
            {
                OnRemoveGradeBuilding?.Invoke(foundation, foundation.X, foundation.Y, useFx);
            }
            OnRemoveGradeBuildingWithDescription?.Invoke(foundation.CurrentGradeDescription);
            return new Right<IValue, IBuilding>(foundation);
        }

        // PORTED_RVA: 0x5717450
        public ECheckBuilding CheckBuildWall(IEntity player, int x, int y, IGradableBuildingDescription description, int grade = 0)
        {
            var gradeDescription = description.Grades[grade];
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!CheckWallCoords(x, y))
            {
                return ECheckBuilding.ERROR;
            }
            if (WallGrid[x, y].Item != null || !CheckWallFurnitureRequirement(x, y))
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsWallCellDisabled(x, y))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsWallCellLocked(x, y))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!CheckWallFoundationRequirement(x, y, gradeDescription))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            if (!gradeDescription.BuildRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (!gradeDescription.InstantBuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x5717b58
        public async IAwaiter<IEither<IValue, (IBuilding, PaymentResult)>> BuildGradeWall(IEntity playerEntity, int x, int y, IGradableBuildingDescription description, int gradeIndex, bool sendEvent = false)
        {
            var commandContext = ServerBuildCommandContext.GetBuildBuildingContext(description.Id, x, y, 0, gradeIndex);
            var (result, _) = await description.ServerBuildingAdapter.BuildOnServer(playerEntity.Context, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, (IBuilding, PaymentResult)>(result.AsLeft);
            }
            var guid = result.AsRight.AsString();
            var index = Walls.AddItem(guid, description, gradeIndex, false);
            var wallModel = Walls[index];
            wallModel.SetPosition(x, y);
            var paymentResult = OnWallBuilt(playerEntity, x, y, sendEvent, wallModel, index, false);
            return new Right<IValue, (IBuilding, PaymentResult)>((wallModel, paymentResult));
        }

        // PORTED_RVA: 0x5713dc4
        private PaymentResult OnWallBuilt(IEntity playerEntity, int x, int y, bool sendEvent, IGradableBuilding wallModel, string index, bool ignoreBuildPrice)
        {
            var currentGradeDescription = wallModel.CurrentGradeDescription;
            var paymentResult = ignoreBuildPrice
                ? PaymentResult.EmptyResultInstance
                : currentGradeDescription.InstantBuildPrice.Pay(playerEntity, null, 1);
            currentGradeDescription.BuildReward.Award(playerEntity, null);
            WallGrid.SetItem(x, y, new IndexedItem(wallModel.GradableBuildingDescription.Id, index));
            wallModel.BuildingCommunications.SetToDefault();
            if (sendEvent)
            {
                OnAddGradeBuilding?.Invoke(wallModel, x, y);
            }
            OnAddGradeBuildingWithDescription?.Invoke(currentGradeDescription);
            return paymentResult;
        }

        // PORTED_RVA: 0x57167bc
        public ECheckBuilding CheckRemoveWall(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetWallModel(x, y, out var wall))
            {
                return ECheckBuilding.ERROR;
            }
            if (TryGetWallDecorModel(x, y, out _))
            {
                return ECheckBuilding.ERROR_WALL_DECOR_ON_WALL;
            }
            if (!wall.Description.RemoveRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x5717ef4
        public ECheckBuilding CheckPickUpWall(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetWallModel(x, y, out var wall))
            {
                return ECheckBuilding.ERROR;
            }
            if (TryGetWallDecorModel(x, y, out _))
            {
                return ECheckBuilding.ERROR_WALL_DECOR_ON_WALL_PICK_UP;
            }
            if (!wall.Description.RemoveRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (wall.IsBroken)
            {
                return ECheckBuilding.ERROR_BROKEN;
            }
            if (!CanPlaceBuildingStack(player, wall))
            {
                return ECheckBuilding.ERROR_NO_INVENTORY_PLACE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571819c
        public async IAwaiter<IEither<IValue, IBuilding>> RemoveWall(int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var wall = Walls[WallGrid[x, y].Item.Index];
            return await RemoveWall(wall, sendEvent, useFx);
        }

        // PORTED_RVA: 0x571829c
        public async IAwaiter<IEither<IValue, IBuilding>> RemoveWall(IGradableBuilding wall, bool sendEvent = false, bool useFx = false)
        {
            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(wall.GradableBuildingDescription.Id, wall.Guid, wall.X, wall.Y);
            var (result, _) = await wall.GradableBuildingDescription.ServerBuildingAdapter.RemoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }

            var currentLocation = _entityContext.Location;
            if (currentLocation != null && !currentLocation.IsRadioDefenceActive)
            {
                _entityContext.AnalyticsManager.DestroyBuilding(wall.CurrentGradeDescription.Id, false);
            }

            WallGrid.RemoveItem(wall.X, wall.Y);
            Walls.RemoveItem(wall.UId);

            if (TryGetWallDecorModel(wall.X, wall.Y, out _))
            {
                var decorResult = await RemoveWallDecor(_entityContext.Player, _entityContext.Location, wall.X, wall.Y, true, false);
                if (decorResult.IsLeft)
                {
                    return decorResult;
                }
            }

            if (sendEvent)
            {
                OnRemoveGradeBuilding?.Invoke(wall, wall.X, wall.Y, useFx);
            }
            OnRemoveGradeBuildingWithDescription?.Invoke(wall.CurrentGradeDescription);
            return new Right<IValue, IBuilding>(wall);
        }

        // PORTED_RVA: 0x57183a4
        public async IAwaiter<IEither<IValue, IBuilding>> PickUpWall(int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var wall = Walls[WallGrid[x, y].Item.Index];
            return await PickUpWall(wall, sendEvent, useFx);
        }

        // PORTED_RVA: 0x57184a4
        public async IAwaiter<IEither<IValue, IBuilding>> PickUpWall(IGradableBuilding wall, bool sendEvent = false, bool useFx = false)
        {
            if (!CanPlaceBuildingStack(_entityContext.Player, wall))
            {
                return new Left<IValue, IBuilding>(new StringValue("No inventory place for building stack"));
            }

            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(wall.GradableBuildingDescription.Id, wall.Guid, wall.X, wall.Y);
            var (result, _) = await wall.GradableBuildingDescription.ServerBuildingAdapter.UnsetOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }

            AddBuildingStackToInventory(_entityContext.Player, wall);
            WallGrid.RemoveItem(wall.X, wall.Y);
            Walls.RemoveItem(wall.UId);
            _entityContext.AnalyticsManager.PickUpBuilding(wall.CurrentGradeDescription.Id);
            if (sendEvent)
            {
                OnRemoveGradeBuilding?.Invoke(wall, wall.X, wall.Y, useFx);
            }
            OnRemoveGradeBuildingWithDescription?.Invoke(wall.CurrentGradeDescription);
            return new Right<IValue, IBuilding>(wall);
        }

        // PORTED_RVA: 0x5716d74
        private bool CanPlaceBuildingStack(IEntity player, IBuilding building)
        {
            if (!building.ReturnStackOnRemove)
            {
                return true;
            }
            var stack = CreateBuildingStack(player, building);
            if (stack == null)
            {
                return false;
            }
            return player.Get<CharacterModel>("character").Inventories.CanPlaceAll(stack);
        }

        // PORTED_RVA: 0x5718a50
        private void AddBuildingStackToInventory(IEntity player, IBuilding building)
        {
            if (!building.ReturnStackOnRemove)
            {
                return;
            }
            var stack = CreateBuildingStack(player, building);
            if (stack == null)
            {
                return;
            }
            player.Get<CharacterModel>("character").Inventories.Add(stack);
        }

        // PORTED_RVA: 0x57185ac
        private IInventoryStack CreateBuildingStack(IEntity player, IBuilding building)
        {
            var id = building.Description.Id;
            if (!player.Context.References.InventoryStacks.TryGetValue(id, out var stackDescription))
            {
                return null;
            }
            var stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, id, stackDescription, EmptyRaw.Default);
            stack.SetAmount(1);
            if (building is ImprovableContainerFurnitureBuilding improvableContainer)
            {
                if (stack is ImprovableFurnitureInventoryStack improvableStack)
                {
                    improvableStack.Level = improvableContainer.Level;
                    return improvableStack;
                }
                return null;
            }
            return stack;
        }

        // PORTED_RVA: 0x5718c48
        public ECheckBuilding CheckFoundationGrade(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetFoundationModel(x, y, out var foundation))
            {
                return ECheckBuilding.ERROR;
            }
            if (foundation.NextGradeDescription == null)
            {
                return ECheckBuilding.ERROR;
            }
            if (!foundation.NextGradeDescription.BuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x5718eb4
        public async IAwaiter<IEither<IValue, IBuilding>> FoundationGrade(IEntity player, int x, int y)
        {
            if (!TryGetFoundationModel(x, y, out var foundation))
            {
                return new Left<IValue, IBuilding>(new BoolValue(false));
            }
            return await GradableBuildingGrade(player, foundation);
        }

        // PORTED_RVA: 0x5718fb0
        public ECheckBuilding CheckWallGrade(IEntity player, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetWallModel(x, y, out var wall))
            {
                return ECheckBuilding.ERROR;
            }
            if (wall.NextGradeDescription == null)
            {
                return ECheckBuilding.ERROR;
            }
            if (!wall.NextGradeDescription.BuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            if (!CheckWallFoundationRequirement(x, y, wall.NextGradeDescription))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x57192a8
        public async IAwaiter<IEither<IValue, IBuilding>> WallGrade(IEntity player, int x, int y)
        {
            if (!TryGetWallModel(x, y, out var wall))
            {
                return new Left<IValue, IBuilding>(new BoolValue(false));
            }
            return await GradableBuildingGrade(player, wall);
        }

        // PORTED_RVA: 0x57193a4
        private async IAwaiter<IEither<IValue, IBuilding>> GradableBuildingGrade(IEntity player, IGradableBuilding building)
        {
            var commandContext = ServerBuildCommandContext.GetUpgradeBuildingContext(building.GradableBuildingDescription.Id, building.Guid, building.X, building.Y);
            var (result, _) = await building.GradableBuildingDescription.ServerBuildingAdapter.UpgradeOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }
            building.Grade(player);
            return new Right<IValue, IBuilding>(building);
        }

        // PORTED_RVA: 0x57194a0
        public IEither<IValue, IFurnitureBuilding> ReplaceClientFurniture(IFurnitureBuilding currentBuilding, IFurnitureBuildingDescription nextBuildingDescription, IEntity player)
        {
            UnsetFurnitureOnClient(currentBuilding, true, false, currentBuilding.RotationIndex, currentBuilding.FurnitureDescription);
            return BuildFurnitureOnClient(player, player.Context.Location, currentBuilding.Guid, nextBuildingDescription, currentBuilding.X, currentBuilding.Y, currentBuilding.RotationIndex, true, true);
        }

        // PORTED_RVA: 0x5719e38
        public ECheckBuilding CheckBuildFurniture(IEntity player, int x, int y, int rotationIndex, IFurnitureBuildingDescription description)
        {
            var rect = description.CalcNecessaryPlace(x, y, rotationIndex);
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!description.BuildRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (!description.RoomRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_ROOM_REQUIREMENT;
            }
            if (!CheckWallsDecorNearbyFurnitureRect(rect, description))
            {
                return ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR;
            }
            if (!FurnitureGrid.RectInsideGrid(rect) || !FurnitureGrid.IsRectFree(rect) || !CheckFurnitureRectWallsFree(rect))
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsRectDisabled(rect))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsRectLocked(rect))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!description.BuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            if (Furnitures.CountFurniture(description) >= (int)description.MaxAmount.Generate(player, arguments))
            {
                return ECheckBuilding.ERROR_LIMIT;
            }
            if (description.MaxBuildingsOnLocationRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_LIMIT;
            }
            if (!CheckFurnitureRectFoundationLevel(rect, description))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571ac68
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> BuildFurniture(IEntity player, IEntity location, int x, int y, int rotateIndex, IFurnitureBuildingDescription description, bool sendEvent, bool ignoreBuildPrice = false)
        {
            var commandContext = ServerBuildCommandContext.GetBuildBuildingContext(description.Id, x, y, rotateIndex, 0);
            var (result, _) = await description.ServerBuildingAdapter.BuildOnServer(player.Context, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(result.AsLeft);
            }
            return BuildFurnitureOnClient(player, location, result.AsRight.AsString(), description, x, y, rotateIndex, sendEvent, ignoreBuildPrice);
        }

        // PORTED_RVA: 0x5719b78
        private IEither<IValue, IFurnitureBuilding> BuildFurnitureOnClient(IEntity player, IEntity location, string newBuildingGuid, IFurnitureBuildingDescription description, int x, int y, int rotateIndex, bool sendEvent, bool ignoreBuildPrice)
        {
            var index = Furnitures.AddItem(newBuildingGuid, description);
            var furnitureModel = Furnitures[index];
            furnitureModel.SetPosition(x, y);
            furnitureModel.Get<IntProperty>("rotation").Value = rotateIndex;
            return OnFurnitureBuilt(player, location, x, y, rotateIndex, sendEvent, furnitureModel, index, ignoreBuildPrice);
        }

        // PORTED_RVA: 0x57143b8
        private IEither<IValue, IFurnitureBuilding> OnFurnitureBuilt(IEntity player, IEntity location, int x, int y, int rotateIndex, bool sendEvent, IFurnitureBuilding furnitureModel, string index, bool ignoreBuildPrice)
        {
            furnitureModel.CreationInit();
            var arguments = new Arguments();
            arguments.AddEntity("building", furnitureModel);
            arguments.AddEntity("location", location);
            arguments.AddEntity("player", player);
            if (furnitureModel is WorkbenchFurnitureBuilding workbenchBuilding)
            {
                arguments.AddEntity("workbench", workbenchBuilding.Workbench);
            }
            if (!ignoreBuildPrice)
            {
                furnitureModel.FurnitureDescription.BuildPrice.Pay(player, arguments, 1);
            }
            furnitureModel.FurnitureDescription.BuildReward.Award(player, arguments);
            GridAddFurniture(x, y, rotateIndex, furnitureModel.FurnitureDescription, new IndexedItem(furnitureModel.FurnitureDescription.Id, index));
            furnitureModel.BuildingCommunications.SetToDefault();
            if (sendEvent)
            {
                OnAddFurniture?.Invoke(furnitureModel, x, y);
            }
            OnAddFurnitureBuilding?.Invoke(furnitureModel);
            return new Right<IValue, IFurnitureBuilding>(furnitureModel);
        }

        // PORTED_RVA: 0x571af1c
        public ECheckBuilding CheckBuildWallDecor(IEntity player, int x, int y, IFurnitureBuildingDescription description)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!description.BuildRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_REQUIREMENT;
            }
            if (!TryGetWallModel(x, y, out var wall) || !CheckWallDecorPlace(x, y, null))
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsWallCellDisabled(x, y))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsWallCellLocked(x, y))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!description.BuildPrice.Check(player, arguments, 1))
            {
                return ECheckBuilding.ERROR_PRICE;
            }
            if (WallDecors.CountFurniture(description) >= (int)description.MaxAmount.Generate(player, arguments))
            {
                return ECheckBuilding.ERROR_LIMIT;
            }
            if (description.MaxBuildingsOnLocationRequirement.Check(player, arguments))
            {
                return ECheckBuilding.ERROR_LIMIT;
            }
            if (!description.WallChecker.Check(wall))
            {
                return ECheckBuilding.ERROR_WALL_LEVEL;
            }
            if (!CheckFurnitureNearbyWallDecor(x, y))
            {
                return ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571b32c
        public bool CheckWallDecorPlace(int x, int y, IndexedItem translatedItem = null)
        {
            var isPointFree = translatedItem == null
                ? WallDecorGrid.IsPointFree(x, y)
                : WallDecorGrid.IsPointFree(x, y, translatedItem);
            return isPointFree && TryGetWallModel(x, y, out var wall) && !wall.IsBroken;
        }

        // PORTED_RVA: 0x571b69c
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> BuildWallDecor(IEntity playerEntity, int x, int y, IFurnitureBuildingDescription description, bool sendEvent = false)
        {
            var commandContext = ServerBuildCommandContext.GetBuildBuildingContext(description.Id, x, y, 0, 0);
            var (result, _) = await description.ServerBuildingAdapter.BuildOnServer(playerEntity.Context, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(result.AsLeft);
            }
            var guid = result.AsRight.AsString();
            var index = WallDecors.AddItem(guid, description);
            var wallDecorModel = WallDecors[index];
            wallDecorModel.SetPosition(x, y);
            wallDecorModel.CreationInit();
            var arguments = new Arguments();
            arguments.AddEntity("building", wallDecorModel);
            arguments.AddEntity("location", playerEntity.Context.Location);
            arguments.AddEntity("player", playerEntity);
            wallDecorModel.FurnitureDescription.BuildPrice.Pay(playerEntity, arguments, 1);
            wallDecorModel.FurnitureDescription.BuildReward.Award(playerEntity, arguments);
            WallDecorGrid.SetItem(x, y, new IndexedItem(wallDecorModel.FurnitureDescription.Id, index));
            if (sendEvent)
            {
                OnAddWallDecor?.Invoke(wallDecorModel, x, y);
            }
            OnAddWallDecorBuilding?.Invoke(wallDecorModel);
            return new Right<IValue, IFurnitureBuilding>(wallDecorModel);
        }

        // PORTED_RVA: 0x571b7c0
        public ECheckBuilding CheckRemoveWallDecor(IEntity player, int x, int y)
        {
            if (!TryGetWallDecorModel(x, y, out var wallDecor))
            {
                return ECheckBuilding.ERROR;
            }
            var description = wallDecor.FurnitureDescription;
            if (!description.PickUpRequirement.Check(wallDecor, null))
            {
                return ECheckBuilding.ERROR_NOT_PICKABLE;
            }
            if (!description.RemoveRequirement.Check(player, player.Context.Arguments) || !CanPlaceBuildingStack(player, wallDecor))
            {
                return ECheckBuilding.ERROR_NO_INVENTORY_PLACE;
            }
            if (!wallDecor.CheckNothingInside())
            {
                return ECheckBuilding.ERROR_SOMETHING_INSIDE;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571bb98
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> RemoveWallDecor(IEntity player, IEntity location, int x, int y, bool sendEvent = false)
        {
            return await RemoveWallDecor(player, location, x, y, sendEvent, true);
        }

        // PORTED_RVA: 0x571bcbc
        private async IAwaiter<IEither<IValue, IFurnitureBuilding>> RemoveWallDecor(IEntity player, IEntity location, int x, int y, bool sendEvent, bool awardRemoveReward)
        {
            var wallDecor = WallDecors[WallDecorGrid[x, y].Item.Index];
            var description = wallDecor.FurnitureDescription;
            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(description.Id, wallDecor.Guid, wallDecor.X, wallDecor.Y);
            var (result, _) = await description.ServerBuildingAdapter.RemoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(result.AsLeft);
            }
            var arguments = new Arguments();
            arguments.AddEntity("building", wallDecor);
            arguments.AddEntity("location", location);
            if (awardRemoveReward)
            {
                AddBuildingStackToInventory(player, wallDecor);
                description.RemoveReward.Award(player, arguments);
            }
            WallDecorGrid.RemoveItem(wallDecor.X, wallDecor.Y);
            WallDecors.RemoveItem(wallDecor.UId);
            if (sendEvent)
            {
                OnRemoveWallDecor?.Invoke(wallDecor, wallDecor.X, wallDecor.Y, false);
            }
            OnRemoveWallDecorBuilding?.Invoke(wallDecor);
            return new Right<IValue, IFurnitureBuilding>(wallDecor);
        }

        // PORTED_RVA: 0x571bdf4
        public void AddExistingFurnitureBuilding(IFurnitureBuilding building, int x, int y, bool sendEvent)
        {
            var index = Furnitures.AddItem(building);
            GridAddFurniture(x, y, building.RotationIndex, building.FurnitureDescription, new IndexedItem(building.FurnitureDescription.Id, index));
            if (sendEvent)
            {
                OnAddFurniture?.Invoke(building, x, y);
            }
        }

        // PORTED_RVA: 0x571c11c
        public ECheckBuilding CheckRemoveFurniture(IEntity player, IEntity location, int x, int y)
        {
            var arguments = PrepareArgumentsCoordinates(x, y);
            if (!TryGetFurnitureModel(x, y, out var furniture))
            {
                return ECheckBuilding.ERROR;
            }
            var description = furniture.FurnitureDescription;
            if (!description.PickUpRequirement.Check(furniture, arguments))
            {
                return ECheckBuilding.ERROR_NOT_PICKABLE;
            }
            if (!description.RemoveRequirement.Check(player, arguments) || !CanPlaceBuildingStack(player, furniture))
            {
                return ECheckBuilding.ERROR_NO_INVENTORY_PLACE;
            }
            if (!furniture.CheckNothingInside())
            {
                return ECheckBuilding.ERROR_SOMETHING_INSIDE;
            }
            if (furniture.CheckBroken(location))
            {
                return ECheckBuilding.ERROR_BROKEN;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571c508
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> RemoveFurniture(IEntity player, IEntity location, int x, int y, bool sendEvent)
        {
            var furnitureBuilding = Furnitures[FurnitureGrid[x, y].Item.Index];
            var furnitureDescription = furnitureBuilding.FurnitureDescription;
            var result = await UnsetFurniture(location, x, y, sendEvent, false);
            if (result.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(result.AsLeft);
            }
            var arguments = new Arguments();
            arguments.AddEntity("building", furnitureBuilding);
            arguments.AddEntity("location", location);
            furnitureDescription.RemoveReward.Award(player, arguments);
            AddBuildingStackToInventory(player, furnitureBuilding);
            return result;
        }

        // PORTED_RVA: 0x571c630
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> UnsetFurniture(IEntity location, int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var furniture = Furnitures[FurnitureGrid[x, y].Item.Index];
            return await UnsetFurniture(location, furniture, sendEvent, useFx);
        }

        // PORTED_RVA: 0x571c750
        public async IAwaiter<IEither<IValue, IFurnitureBuilding>> UnsetFurniture(IEntity location, IFurnitureBuilding furniture, bool sendEvent = false, bool useFx = false)
        {
            var furnitureDescription = furniture.FurnitureDescription;
            var furnitureRotation = furniture.RotationIndex;
            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(furnitureDescription.Id, furniture.Guid, furniture.X, furniture.Y);
            var (result, _) = await furnitureDescription.ServerBuildingAdapter.UnsetOnServer(location.Context, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IFurnitureBuilding>(result.AsLeft);
            }
            UnsetFurnitureOnClient(furniture, sendEvent, useFx, furnitureRotation, furnitureDescription);
            return new Right<IValue, IFurnitureBuilding>(furniture);
        }

        // PORTED_RVA: 0x5719828
        private void UnsetFurnitureOnClient(IFurnitureBuilding furniture, bool sendEvent, bool useFx, int furnitureRotation, IFurnitureBuildingDescription furnitureDescription)
        {
            GridRemoveFurniture(furniture.X, furniture.Y, furnitureRotation, furnitureDescription);
            Furnitures.RemoveItem(furniture.UId);
            if (sendEvent)
            {
                OnRemoveFurniture?.Invoke(furniture, furniture.X, furniture.Y, useFx);
            }
            OnRemoveFurnitureBuilding?.Invoke(furniture);
        }

        // PORTED_RVA: 0x571c9c4
        public ECheckBuilding CheckTranslateFurniture(IEntity entity, int oldX, int oldY, int newX, int newY, int newRotationIndex)
        {
            if (!TryGetFurnitureModel(oldX, oldY, out var furniture))
            {
                return ECheckBuilding.ERROR;
            }
            var oldItem = FurnitureGrid[oldX, oldY].Item;
            var description = furniture.FurnitureDescription;
            var rect = description.CalcNecessaryPlace(newX, newY, newRotationIndex);
            var arguments = PrepareArgumentsCoordinates(newX, newY);
            if (!CheckFurnitureRectPlace(rect, oldItem))
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsRectDisabled(rect))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsRectLocked(rect))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!CheckFurnitureRectFoundationLevel(rect, description))
            {
                return ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
            }
            if (!description.RoomRequirement.Check(entity, arguments))
            {
                return ECheckBuilding.ERROR_ROOM_REQUIREMENT;
            }
            if (!description.MoveRequirement.Check(entity, arguments))
            {
                return ECheckBuilding.ERROR_MOVE_REQUIREMENT;
            }
            if (!CheckWallsDecorNearbyFurnitureRect(rect, description))
            {
                return ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571cf9c
        public ECheckBuilding CheckTranslateWallDecor(IEntity entity, int oldX, int oldY, int newX, int newY)
        {
            if (!TryGetWallDecorModel(oldX, oldY, out var wallDecor))
            {
                return ECheckBuilding.ERROR;
            }
            var oldItem = WallDecorGrid[oldX, oldY].Item;
            var arguments = PrepareArgumentsCoordinates(newX, newY);
            if (!TryGetWallModel(newX, newY, out var wall) || !CheckWallDecorPlace(newX, newY, oldItem))
            {
                return ECheckBuilding.ERROR_PLACE;
            }
            if (IsWallCellDisabled(newX, newY))
            {
                return ECheckBuilding.ERROR_CELL_DISABLED;
            }
            if (IsWallCellLocked(newX, newY))
            {
                return ECheckBuilding.ERROR_CELL_LOCKED;
            }
            if (!wallDecor.FurnitureDescription.WallChecker.Check(wall))
            {
                return ECheckBuilding.ERROR_WALL_LEVEL;
            }
            if (!wallDecor.Description.MoveRequirement.Check(entity, arguments))
            {
                return ECheckBuilding.ERROR_MOVE_REQUIREMENT;
            }
            if (!CheckFurnitureNearbyWallDecor(newX, newY))
            {
                return ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR;
            }
            return ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x571d344
        public async IAwaiter<IEither<IValue, IValue>> TranslateFurniture(int oldX, int oldY, int newX, int newY, int newRotationIndex)
        {
            var oldItem = FurnitureGrid[oldX, oldY].Item;
            var furniture = Furnitures[oldItem.Index];
            var rotationProperty = furniture.Get<IntProperty>("rotation");
            var oldRotation = rotationProperty.Value;
            var description = furniture.FurnitureDescription;
            var commandContext = ServerBuildCommandContext.GetMoveBuildingContext(oldX, oldY, furniture.Guid, furniture.Description.Id, newX, newY, newRotationIndex);
            var (result, _) = await description.ServerBuildingAdapter.MoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IValue>(result.AsLeft);
            }
            GridRemoveFurniture(oldX, oldY, oldRotation, description);
            GridAddFurniture(newX, newY, newRotationIndex, description, oldItem);
            furniture.SetPosition(newX, newY);
            rotationProperty.Value = newRotationIndex;
            furniture.BuildingCommunications.SetToDefault();
            OnTranslateFurnitureBuilding?.Invoke(furniture, oldX, oldY, newX, newY);
            return new Right<IValue, IValue>(new NullValue());
        }

        // PORTED_RVA: 0x571d44c
        public async IAwaiter<IEither<IValue, IValue>> TranslateWallDecor(int oldX, int oldY, int newX, int newY)
        {
            if (!TryGetWallDecorModel(oldX, oldY, out var wallDecor))
            {
                return new Left<IValue, IValue>(new BoolValue(false));
            }
            var oldItem = WallDecorGrid[oldX, oldY].Item;
            var description = wallDecor.FurnitureDescription;
            var commandContext = ServerBuildCommandContext.GetMoveBuildingContext(oldX, oldY, wallDecor.Guid, wallDecor.Description.Id, newX, newY, 0);
            var (result, _) = await description.ServerBuildingAdapter.MoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IValue>(result.AsLeft);
            }
            WallDecorGrid.RemoveItem(oldX, oldY);
            WallDecorGrid.SetItem(newX, newY, oldItem);
            wallDecor.SetPosition(newX, newY);
            wallDecor.BuildingCommunications.SetToDefault();
            OnTranslateWallDecorBuilding?.Invoke(wallDecor, oldX, oldY, newX, newY);
            return new Right<IValue, IValue>(new NullValue());
        }

        // PORTED_RVA: 0x571c870
        private void GridRemoveFurniture(int x, int y, int rotationIndex, IFurnitureBuildingDescription description)
        {
            var rect = description.CalcNecessaryPlace(x, y, rotationIndex);
            FurnitureGrid.RemoveRectItem(rect);
        }

        // PORTED_RVA: 0x571adc0
        private void GridAddFurniture(int x, int y, int rotationIndex, IFurnitureBuildingDescription description, IndexedItem item)
        {
            var rect = description.CalcNecessaryPlace(x, y, rotationIndex);
            FurnitureGrid.SetRectItem(rect, item);
        }

        // PORTED_RVA: 0x571a3a4
        public bool CheckWallsDecorNearbyFurnitureRect(RectInt rect, IFurnitureBuildingDescription description)
        {
            if (!description.ContainsTag("too_big_for_wall_decor"))
            {
                return true;
            }
            return CheckFurnitureRectWallDecorsFree(rect);
        }

        // PORTED_RVA: 0x571b51c
        public bool CheckFurnitureNearbyWallDecor(int wallDecorX, int wallDecorY)
        {
            var (fx, fy) = WallDecorToFurnitureCoords(wallDecorX, wallDecorY);
            if (!TryGetFurnitureModel(fx, fy, out var furniture))
            {
                return true;
            }
            return !furniture.FurnitureDescription.ContainsTag("too_big_for_wall_decor");
        }

        // PORTED_RVA: 0x57179b4
        public bool CheckWallFoundationRequirement(int wallPositionX, int wallPositionY, IGradeDescription description)
        {
            for (int i = 0; i < 2; i++)
            {
                var (fx, fy) = WallToFoundationCoords(wallPositionX, wallPositionY, i);
                if (FoundationGrid.PointInsideGrid(fx, fy) && FoundationLevel(fx, fy) >= description.FoundationLevelRequirement)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5716714
        private IEnumerable<IGradableBuilding> RequiredFoundations(int wallPositionX, int wallPositionY, IGradeDescription description)
        {
            for (int i = 0; i < 2; i++)
            {
                var (fx, fy) = WallToFoundationCoords(wallPositionX, wallPositionY, i);
                if (FoundationGrid.PointInsideGrid(fx, fy) && FoundationLevel(fx, fy) >= description.FoundationLevelRequirement)
                {
                    yield return Foundations[FoundationGrid[fx, fy].Item.Index];
                }
            }
        }

        // PORTED_RVA: 0x5716f70
        private bool IsOnlySupportingFoundation(IGradableBuilding foundation, int wallPositionX, int wallPositionY, IGradeDescription description)
        {
            var required = RequiredFoundations(wallPositionX, wallPositionY, description).ToList();
            return required.Count == 1 && required[0] == foundation;
        }

        // PORTED_RVA: 0x57177b8
        public bool CheckWallFurnitureRequirement(int x, int y)
        {
            var (item1, item2) = GetFurnitureNearWall(x, y);
            if (item1 != null && item2 != null)
            {
                return !(item1.Id == item2.Id && item1.Index == item2.Index);
            }
            return true;
        }

        // PORTED_RVA: 0x571d864
        public (IndexedItem, IndexedItem) GetFurnitureNearWall(int x, int y)
        {
            var (x1, y1) = WallToFurnitureCoords(x, y, 0);
            var (x2, y2) = WallToFurnitureCoords(x, y, 1);
            var item1 = FurnitureGrid.PointInsideGrid(x1, y1) ? FurnitureGrid[x1, y1].Item : null;
            var item2 = FurnitureGrid.PointInsideGrid(x2, y2) ? FurnitureGrid[x2, y2].Item : null;
            return (item1, item2);
        }

        // PORTED_RVA: 0x571a49c
        private bool CheckFurnitureRectWallsFree(RectInt rect)
        {
            var (leftX, _) = FurnitureToLeftWallCoords(rect.xMin, rect.yMin);
            var (_, upY) = FurnitureToUpWallCoords(rect.xMin, rect.yMin);
            var (rightX, _) = FurnitureToRightWallCoords(rect.xMax - 1, rect.yMax - 1);
            var (_, bottomY) = FurnitureToBottomWallCoords(rect.xMax - 1, rect.yMax - 1);
            int x = leftX + 1;
            int y = upY + 1;
            return WallGrid.IsRectFree(new RectInt(x, y, rightX - x, bottomY - y));
        }

        // PORTED_RVA: 0x571d544
        private bool CheckFurnitureRectWallDecorsFree(RectInt rect)
        {
            for (int x = rect.xMin; x < rect.xMax; x++)
            {
                for (int y = rect.yMin; y < rect.yMax; y++)
                {
                    var (bx, by) = FurnitureToBottomWallCoords(x, y);
                    var (rx, ry) = FurnitureToRightWallCoords(x, y);
                    if (TryGetWallDecorModel(bx, by, out _) || TryGetWallDecorModel(rx, ry, out _))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x571a96c
        public bool CheckFurnitureRectFoundationLevel(RectInt rect, IFurnitureBuildingDescription description)
        {
            int foundationCount = 0;
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    if (!FoundationGrid.PointInsideGrid(x, y))
                    {
                        return false;
                    }
                    if (TryGetFoundationModel(x, y, out var foundation))
                    {
                        foundationCount++;
                    }
                    if (!description.FoundamentChecker.Check(foundation))
                    {
                        return false;
                    }
                }
            }
            return foundationCount == 0 || foundationCount == description.SizeX * description.SizeZ;
        }

        // PORTED_RVA: 0x571cdb8
        public bool CheckFurnitureRectPlace(RectInt necessaryPlace, IndexedItem oldFurnitureItem = null)
        {
            if (!FurnitureGrid.RectInsideGrid(necessaryPlace) || !CheckFurnitureRectWallsFree(necessaryPlace))
            {
                return false;
            }
            return oldFurnitureItem == null
                ? FurnitureGrid.IsRectFree(necessaryPlace)
                : FurnitureGrid.IsRectFree(necessaryPlace, oldFurnitureItem);
        }

        // PORTED_RVA: 0x5715ea0
        public bool TryGetFoundationModel(int x, int y, out IGradableBuilding model)
        {
            model = null;
            if (!FoundationGrid.PointInsideGrid(x, y) || FoundationGrid[x, y].Item == null)
            {
                return false;
            }
            model = Foundations[FoundationGrid[x, y].Item.Index];
            return true;
        }

        // PORTED_RVA: 0x57164a8
        public bool TryGetWallModel(int x, int y, out IGradableBuilding model)
        {
            model = null;
            if (!WallGrid.PointInsideGrid(x, y) || WallGrid[x, y].Item == null)
            {
                return false;
            }
            model = Walls[WallGrid[x, y].Item.Index];
            return true;
        }

        // PORTED_RVA: 0x5717c88
        public bool TryGetWallDecorModel(int x, int y, out IFurnitureBuilding model)
        {
            model = null;
            if (!WallDecorGrid.PointInsideGrid(x, y) || WallDecorGrid[x, y].Item == null)
            {
                return false;
            }
            model = WallDecors[WallDecorGrid[x, y].Item.Index];
            return true;
        }

        // PORTED_RVA: 0x571610c
        public bool TryGetFurnitureModel(int x, int y, out IFurnitureBuilding model)
        {
            model = null;
            if (!FurnitureGrid.PointInsideGrid(x, y) || FurnitureGrid[x, y].Item == null)
            {
                return false;
            }
            model = Furnitures[FurnitureGrid[x, y].Item.Index];
            return true;
        }

        // PORTED_RVA: 0x571d798
        private int FoundationLevel(int x, int y)
        {
            return FoundationLevel(FoundationGrid[x, y].Item);
        }

        // PORTED_RVA: 0x571dcc0
        private int FoundationLevel(IndexedItem item)
        {
            if (item == null)
            {
                return 0;
            }
            return Foundations[item.Index].GradeIndex + 1;
        }

        // PORTED_RVA: 0x5717794
        private bool CheckWallCoords(int x, int y)
        {
            return x % 2 != y % 2;
        }

        // PORTED_RVA: 0x571db08
        private (int, int) FurnitureToLeftWallCoords(int x, int y)
        {
            return (x * 2, y * 2 + 1);
        }

        // PORTED_RVA: 0x571dbe0
        private (int, int) FurnitureToRightWallCoords(int x, int y)
        {
            return (x * 2 + 2, y * 2 + 1);
        }

        // PORTED_RVA: 0x571db74
        private (int, int) FurnitureToUpWallCoords(int x, int y)
        {
            return (x * 2 + 1, y * 2);
        }

        // PORTED_RVA: 0x571dc50
        private (int, int) FurnitureToBottomWallCoords(int x, int y)
        {
            return (x * 2 + 1, y * 2 + 2);
        }

        // PORTED_RVA: 0x5716378
        public (int, int) FoundationToWallCoords(int x, int y, int index)
        {
            switch (index)
            {
                case 0:
                    return (x * 2 + 1, y * 2);
                case 1:
                    return (x * 2, y * 2 + 1);
                case 2:
                    return (x * 2 + 1, y * 2 + 2);
                case 3:
                    return (x * 2 + 2, y * 2 + 1);
                default:
                    throw new Exception();
            }
        }

        // PORTED_RVA: 0x571d6a4
        public (int, int) WallToFoundationCoords(int x, int y, int index)
        {
            if (index >= 0 && index < 2 && CheckWallCoords(x, y))
            {
                if (x % 2 == 0)
                {
                    return (x / 2 - index, (y - 1) / 2);
                }
                return ((x - 1) / 2, y / 2 - index);
            }
            throw new Exception();
        }

        // PORTED_RVA: 0x571db04
        public (int, int) WallToFurnitureCoords(int x, int y, int index)
        {
            return WallToFoundationCoords(x, y, index);
        }

        // PORTED_RVA: 0x571d69c
        public (int, int) WallDecorToFurnitureCoords(int x, int y)
        {
            return WallToFoundationCoords(x, y, 1);
        }

        // PORTED_RVA: 0x571ddfc
        public async IAwaiter<IEither<IValue, IBuilding>> UnsetFoundation(int x, int y, bool sendEvent = false, bool useFx = false)
        {
            var item = FoundationGrid[x, y].Item;
            var foundation = Foundations[item.Index];
            var commandContext = ServerBuildCommandContext.GetRemoveBuildingContext(foundation.GradableBuildingDescription.Id, foundation.Guid, foundation.X, foundation.Y);
            var (result, _) = await foundation.GradableBuildingDescription.ServerBuildingAdapter.RemoveOnServer(_entityContext, commandContext);
            if (result.IsLeft)
            {
                return new Left<IValue, IBuilding>(result.AsLeft);
            }
            FoundationGrid.RemoveItem(x, y);
            Foundations.RemoveItem(item.Index);
            if (sendEvent)
            {
                OnRemoveGradeBuilding?.Invoke(foundation, x, y, useFx);
            }
            OnRemoveGradeBuildingWithDescription?.Invoke(foundation.CurrentGradeDescription);
            return new Right<IValue, IBuilding>(foundation);
        }

        // PORTED_RVA: 0x571defc
        public void InitBuilderFromDescription(LocationModel location)
        {
            var locationDescription = location.Description;
            foreach (var foundation in locationDescription.Buildings.Foundaments)
            {
                SetFoundationFromDescription(foundation);
            }
            foreach (var wall in locationDescription.Buildings.Walls)
            {
                SetWallFromDescription(wall);
            }
            foreach (var furniture in locationDescription.Buildings.Furnitures)
            {
                var pos = furniture.Position;
                SetFurnitureFromDescription(furniture, location, pos.Item1, pos.Item2, furniture.Rotation);
            }
            foreach (var wallDecor in locationDescription.Buildings.WallDecors)
            {
                SetWallDecorFromDescription(wallDecor, location);
            }
            SetFurnitureSlotsFromDescription(location, locationDescription.Buildings);
            _reservedPlacementCells.Clear();
            FillExistingDragBoxCells(location);
            _placementRunner.Run(this, location, locationDescription.PlacementGroups, locationDescription.PlacementLimits);
        }

        // PORTED_RVA: 0x571e990
        private void SetFoundationFromDescription(IBuildingGradeLocationDescription foundationOnLocationDescription)
        {
            var foundationDescription = _entityContext.References.BuilderFoundaments[foundationOnLocationDescription.Id];
            var grade = foundationOnLocationDescription.Grade;
            var pos = foundationOnLocationDescription.Position;
            var index = Foundations.AddItem(string.Empty, foundationDescription, grade, false);
            var model = Foundations[index];
            model.SetPosition(pos.Item1, pos.Item2);
            FoundationGrid.SetItem(pos.Item1, pos.Item2, new IndexedItem(foundationDescription.Id, index));
            model.SetGrade(grade);
        }

        // PORTED_RVA: 0x571ee78
        private void SetWallFromDescription(IBuildingGradeLocationDescription wallOnLocationDescription)
        {
            var wallDescription = _entityContext.References.BuilderWalls[wallOnLocationDescription.Id];
            var grade = wallOnLocationDescription.Grade;
            var pos = wallOnLocationDescription.Position;
            var broken = wallOnLocationDescription.Broken;
            var index = Walls.AddItem(string.Empty, wallDescription, grade, broken);
            var model = Walls[index];
            model.SetPosition(pos.Item1, pos.Item2);
            WallGrid.SetItem(pos.Item1, pos.Item2, new IndexedItem(wallDescription.Id, index));
            model.SetGrade(grade);
        }

        // PORTED_RVA: 0x5720824
        private bool IsRequirementMet(string requirementId)
        {
            if (!_entityContext.References.Requirements.TryGetValue(requirementId, out var container))
            {
                return false;
            }
            return container.Requirement.Check(_entityContext.Player, _entityContext.Arguments);
        }

        // PORTED_RVA: 0x571fdc4
        private void SetFurnitureSlotsFromDescription(LocationModel location, BuildingsDescription buildings)
        {
            var furnitureSlots = buildings.FurnitureSlots;
            if (furnitureSlots.Count == 0)
            {
                return;
            }

            using (CollectionPool<Dictionary<string, List<FurnitureSlotDescription>>, KeyValuePair<string, List<FurnitureSlotDescription>>>.Get(out var slotsByPool))
            {
                foreach (var slot in furnitureSlots)
                {
                    if (!slotsByPool.TryGetValue(slot.Pool, out var poolSlots))
                    {
                        poolSlots = CollectionPool<List<FurnitureSlotDescription>, FurnitureSlotDescription>.Get();
                        slotsByPool[slot.Pool] = poolSlots;
                    }
                    poolSlots.Add(slot);
                }

                foreach (var kvp in slotsByPool)
                {
                    if (TryResolveFurniturePool(kvp.Key, out var pool))
                    {
                        SetFurniturePoolFromDescription(pool, kvp.Value);
                    }
                    CollectionPool<List<FurnitureSlotDescription>, FurnitureSlotDescription>.Release(kvp.Value);
                }
            }

            bool TryResolveFurniturePool(string poolId, out FurniturePoolDescription pool)
            {
                foreach (var localPool in buildings.FurniturePools)
                {
                    if (localPool.Id == poolId)
                    {
                        pool = localPool;
                        return true;
                    }
                }
                return _entityContext.References.BuilderFurniturePools.TryGetValue(poolId, out pool);
            }

            void SetFurniturePoolFromDescription(FurniturePoolDescription pool, List<FurnitureSlotDescription> poolSlots)
            {
                if (pool.Entries.Count == 0)
                {
                    return;
                }

                var random = new System.Random(SeedHash.Of(pool.Id, location.Seed));
                using (CollectionPool<List<FurniturePoolSamplingCopy>, FurniturePoolSamplingCopy>.Get(out var copies))
                {
                    FurniturePoolSamplingCopy.Expand(pool, poolSlots, IsRequirementMet, copies);
                    if (copies.Count == 0)
                    {
                        return;
                    }

                    using (CollectionPool<Dictionary<string, IBuildingFurnitureLocationDescription>, KeyValuePair<string, IBuildingFurnitureLocationDescription>>.Get(out var entriesById))
                    {
                        foreach (var entry in pool.Entries)
                        {
                            entriesById[entry.Id] = entry.Building;
                        }

                        using (SlotAssignmentResolver.Resolve(IsRequirementMet, copies, poolSlots.Count, random, out var assignments))
                        {
                            foreach (var assignment in assignments)
                            {
                                var slot = poolSlots[assignment.SlotIndex];
                                var buildingDescription = entriesById[assignment.EntryId];
                                SetFurnitureFromDescription(buildingDescription, location, slot.Position.Item1, slot.Position.Item2, slot.Rotation);
                            }
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x571f3c0
        private void SetFurnitureFromDescription(IBuildingFurnitureLocationDescription furnitureOnLocationDescription, IEntity location, int x, int z, int rotation)
        {
            var furnitureDescription = _entityContext.References.BuilderFurnitures[furnitureOnLocationDescription.Id];
            var furniture = CreateFurniture(furnitureDescription, x, z, rotation);
            FactoryManager.Factory.Build<IFurnitureInitializer>(furnitureDescription.Type, location, furniture, furnitureOnLocationDescription).Init();
        }

        // PORTED_RVA: 0x5721aa0
        bool IPlacementGrid.CanPutFurniture(IFurnitureBuildingDescription view, int x, int z, int rotation)
        {
            var rect = view.CalcNecessaryPlace(x, z, rotation);
            return CheckFurnitureRectPlace(rect, null) && !IsRectReserved(rect);
        }

        // PORTED_RVA: 0x5721da8
        bool IPlacementGrid.TryReserveCell(int x, int z)
        {
            return FurnitureGrid.PointInsideGrid(x, z) && FurnitureGrid.IsPointFree(x, z) && _reservedPlacementCells.Add((x, z));
        }

        // PORTED_RVA: 0x5721f48
        bool IPlacementGrid.TryGetDragBoxAt(int x, int z, out string dragBoxObjectId)
        {
            return _existingDragBoxCells.TryGetValue((x, z), out dragBoxObjectId);
        }

        // PORTED_RVA: 0x57204f0
        private void FillExistingDragBoxCells(LocationModel location)
        {
            _existingDragBoxCells.Clear();
            foreach (var dragBox in location.DragBoxObjects)
            {
                if (dragBox.PositionWasSet)
                {
                    var cell = location.Description.RealPointToGrid(dragBox.Position);
                    _existingDragBoxCells[(cell.X, cell.Z)] = dragBox.DragBoxObjectId;
                }
            }
        }

        // PORTED_RVA: 0x5721bb0
        private bool IsRectReserved(RectInt rect)
        {
            if (_reservedPlacementCells.Count == 0 && _existingDragBoxCells.Count == 0)
            {
                return false;
            }
            for (int x = rect.xMin; x < rect.xMax; x++)
            {
                for (int z = rect.yMin; z < rect.yMax; z++)
                {
                    if (_reservedPlacementCells.Contains((x, z)) || _existingDragBoxCells.ContainsKey((x, z)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5721ff4
        void IPlacementGrid.PutFurniture(IBuildingFurnitureLocationDescription description, IEntity location, int x, int z, int rotation)
        {
            SetFurnitureFromDescription(description, location, x, z, rotation);
        }

        // PORTED_RVA: 0x57215fc
        private IFurnitureBuilding CreateFurniture(IFurnitureBuildingDescription furnitureDescription, int x, int z, int rotation)
        {
            var index = Furnitures.AddItem(string.Empty, furnitureDescription);
            var furniture = Furnitures[index];
            furniture.CreationInit();
            furniture.SetPosition(x, z);
            furniture.Get<IntProperty>("rotation").Value = rotation;
            GridAddFurniture(x, z, rotation, furnitureDescription, new IndexedItem(furnitureDescription.Id, index));
            furniture.BuildingCommunications.SetToDefault();
            return furniture;
        }

        // PORTED_RVA: 0x571f6f4
        private void SetWallDecorFromDescription(IBuildingFurnitureLocationDescription wallDecorOnLocationDescription, IEntity location)
        {
            var pos = wallDecorOnLocationDescription.Position;
            var furnitureDescription = _entityContext.References.BuilderFurnitures[wallDecorOnLocationDescription.Id];
            var index = WallDecors.AddItem(string.Empty, furnitureDescription);
            var wallDecor = WallDecors[index];
            wallDecor.CreationInit();
            wallDecor.SetPosition(pos.Item1, pos.Item2);
            WallDecorGrid.SetItem(pos.Item1, pos.Item2, new IndexedItem(furnitureDescription.Id, index));
            FactoryManager.Factory.Build<IFurnitureInitializer>(furnitureDescription.Type, location, wallDecor, wallDecorOnLocationDescription).Init();
            OnAddWallDecorBuilding?.Invoke(wallDecor);
        }

        // PORTED_RVA: 0x5721ff8
        public void ClearAll()
        {
            Foundations.Clear();
            Walls.Clear();
            Furnitures.Clear();
            WallDecors.Clear();
            FoundationGrid.Clear();
            WallGrid.Clear();
            FurnitureGrid.Clear();
            WallDecorGrid.Clear();
        }

        // PORTED_RVA: 0x57158f0
        public bool IsCellLocked(int x, int y)
        {
            if (!_gridDescription.HasLockMechanism)
            {
                return false;
            }
            return !_unlockedCells.Contains((x, y));
        }

        // PORTED_RVA: 0x5722424
        public bool IsCellLocked(BuilderCellCoords cell)
        {
            return FoundationGrid.PointInsideGrid(cell.X, cell.Z) && IsCellLocked(cell.X, cell.Z);
        }

        // PORTED_RVA: 0x571a78c
        public bool IsRectLocked(RectInt rect)
        {
            if (!_gridDescription.HasLockMechanism)
            {
                return false;
            }
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    if (!_unlockedCells.Contains((x, y)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5717898
        public bool IsWallCellLocked(int wallX, int wallY)
        {
            if (!_gridDescription.HasLockMechanism)
            {
                return false;
            }
            var (x1, y1) = WallToFoundationCoords(wallX, wallY, 0);
            var (x2, y2) = WallToFoundationCoords(wallX, wallY, 1);
            return IsCellLocked(x1, y1) && IsCellLocked(x2, y2);
        }

        // PORTED_RVA: 0x5715834
        public bool IsCellDisabled(int x, int y)
        {
            return _gridDescription.IsCellDisabled(x, y);
        }

        // PORTED_RVA: 0x571a60c
        public bool IsRectDisabled(RectInt rect)
        {
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    if (_gridDescription.IsCellDisabled(x, y))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5717818
        public bool IsWallCellDisabled(int wallX, int wallY)
        {
            var (x1, y1) = WallToFoundationCoords(wallX, wallY, 0);
            var (x2, y2) = WallToFoundationCoords(wallX, wallY, 1);
            return IsCellDisabled(x1, y1) && IsCellDisabled(x2, y2);
        }

        // PORTED_RVA: 0x5722508
        public void UnlockCell(int x, int y)
        {
            if (_gridDescription.HasLockMechanism && _unlockedCells.Add((x, y)))
            {
                OnCellUnlocked?.Invoke(x, y);
            }
        }

        // PORTED_RVA: 0x5722640
        public void TakeDamageSnapshot()
        {
            _damageSnapshot = BuilderDamageSnapshot.Take(GetDamagedSnapshotBuildings);
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5722798
        public void RestoreFromDamageSnapshot()
        {
            _damageSnapshot.Restore(GetDamagedSnapshotBuildings);
            _damageSnapshot = EmptyBuilderDamageSnapshot.Instance;
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5722968
        private IEnumerable<IBuilding> GetDamagedSnapshotBuildings(string section)
        {
            if (section == "foundaments")
            {
                return Foundations;
            }
            if (section == "walls")
            {
                return Walls;
            }
            if (section == "furnitures")
            {
                return Furnitures;
            }
            if (section == "wall_decors")
            {
                return WallDecors;
            }
            return Enumerable.Empty<IBuilding>();
        }

        // PORTED_RVA: 0x5722acc
        public bool IsSpawnScenarioDone(string scenarioId)
        {
            return _spawnScenariosDone.Contains(scenarioId);
        }

        // PORTED_RVA: 0x5722b24
        public void MarkSpawnScenarioDone(string scenarioId)
        {
            _spawnScenariosDone.Add(scenarioId);
        }

        // PORTED_RVA: 0x5722b7c
        public bool IsFirstWindowOpened(int tier)
        {
            return _firstWindowOpenedTiers.Contains(tier);
        }

        // PORTED_RVA: 0x5722bd4
        public bool MarkFirstWindowOpened(int tier)
        {
            return _firstWindowOpenedTiers.Add(tier);
        }

        // PORTED_RVA: 0x5722c2c
        public void UnlockRegion(string region, LocationModel location)
        {
            if (!_gridDescription.HasLockMechanism || !_gridDescription.TryGetRegionCells(region, out var cells))
            {
                return;
            }
            bool unlockedAny = false;
            foreach (var (x, y) in cells)
            {
                if (_unlockedCells.Add((x, y)))
                {
                    unlockedAny = true;
                    OnCellUnlocked?.Invoke(x, y);
                }
            }
            if (unlockedAny)
            {
                AwardPlotOnUnlock(region, location);
            }
        }

        // PORTED_RVA: 0x5723080
        private void AwardPlotOnUnlock(string region, LocationModel location)
        {
            var gridId = _gridDescription.Id;
            var plotKey = string.IsNullOrEmpty(gridId) ? region : gridId + "__" + region;
            var plots = _entityContext.References.SellableBuilderPlots;
            if (plots == null || !plots.TryGetValue(plotKey, out var plotDescription))
            {
                return;
            }
            TrackPlotUnlock(region, plotDescription.Tier);
            if (plotDescription.OnUnlock == null)
            {
                return;
            }
            var arguments = new Arguments();
            arguments.AddEntity("location", location);
            arguments.AddEntity("player", _entityContext.Player);
            plotDescription.OnUnlock.Award(_entityContext.Player, arguments);
        }

        // PORTED_RVA: 0x5723304
        private void TrackPlotUnlock(string region, int tier)
        {
            var unlockedCount = CountUnlockedRegions() - 1;
            _entityContext.AnalyticsManager.CustomTrack(true, true, "home_extension", "unlock", region, tier, unlockedCount.ToString());
        }

        // PORTED_RVA: 0x57233cc
        private int CountUnlockedRegions()
        {
            int count = 0;
            foreach (var region in _gridDescription.RegionNames)
            {
                count += IsRegionFullyUnlocked(region);
            }
            return count;
        }

        // PORTED_RVA: 0x57236fc
        private int IsRegionFullyUnlocked(string region)
        {
            if (!_gridDescription.TryGetRegionCells(region, out var cells))
            {
                return 0;
            }
            foreach (var cell in cells)
            {
                if (!_unlockedCells.Contains(cell))
                {
                    return 0;
                }
            }
            return 1;
        }

        // PORTED_RVA: 0x5723aa8
        public bool HasLockedRegion()
        {
            if (!_gridDescription.HasLockMechanism)
            {
                return false;
            }
            foreach (var region in _gridDescription.RegionNames)
            {
                if (IsRegionFullyUnlocked(region) == 0)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5723e48
        public bool HasUnlockedNeighbour(string region)
        {
            if (!_gridDescription.HasLockMechanism || !_gridDescription.TryGetRegionCells(region, out var cells))
            {
                return false;
            }
            foreach (var (x, y) in cells)
            {
                if (HasUnlockedNeighbour(x, y))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x57243c8
        public bool HasUnlockedNeighbour(Vector2 cell)
        {
            return HasUnlockedNeighbour(Mathf.RoundToInt(cell.x), Mathf.RoundToInt(cell.y));
        }

        // PORTED_RVA: 0x57241fc
        private bool HasUnlockedNeighbour(int x, int y)
        {
            if (!_gridDescription.HasLockMechanism)
            {
                return false;
            }
            return _unlockedCells.Contains((x, y + 1)) ||
                   _unlockedCells.Contains((x, y - 1)) ||
                   _unlockedCells.Contains((x + 1, y)) ||
                   _unlockedCells.Contains((x - 1, y));
        }

        // PORTED_RVA: 0x572455c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("foundaments", Foundations);
            writer.NextValue();
            writer.WriteKeyValue("walls", Walls);
            writer.NextValue();
            writer.WriteKeyValue("furnitures", Furnitures);
            writer.NextValue();
            writer.WriteKeyValue("wall_decors", WallDecors);

            if (_gridDescription.HasLockMechanism)
            {
                writer.NextValue();
                writer.WriteKeyValue("grid_id", _gridDescription.Id);
                writer.NextValue();
                writer.WriteKey("unlocked_cells");
                writer.WriteArrayStart();
                bool first = true;
                foreach (var (x, y) in _unlockedCells)
                {
                    if (_gridDescription.IsCellLockedByDefault(x, y))
                    {
                        if (!first)
                        {
                            writer.NextValue();
                        }
                        writer.WriteArrayStart();
                        writer.WriteValue(x);
                        writer.NextValue();
                        writer.WriteValue(y);
                        writer.WriteArrayEnd();
                        first = false;
                    }
                }
                writer.WriteArrayEnd();
            }

            if (_spawnScenariosDone.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey("spawn_scenarios_done");
                writer.WriteArrayStart();
                bool first = true;
                foreach (var scenarioId in _spawnScenariosDone)
                {
                    if (!first)
                    {
                        writer.NextValue();
                    }
                    writer.WriteValue(scenarioId);
                    first = false;
                }
                writer.WriteArrayEnd();
            }

            if (_firstWindowOpenedTiers.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey("first_window_opened_tiers");
                writer.WriteArrayStart();
                bool first = true;
                foreach (var tier in _firstWindowOpenedTiers)
                {
                    if (!first)
                    {
                        writer.NextValue();
                    }
                    writer.WriteValue(tier);
                    first = false;
                }
                writer.WriteArrayEnd();
            }

            _damageSnapshot.Serialize(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
