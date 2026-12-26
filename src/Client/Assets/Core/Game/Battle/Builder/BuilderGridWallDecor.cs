// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridWallDecor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderGridWallDecor : global::Assets.Core.Game.Battle.Builder.BuilderGrid
    {
        private global::Assets.Core.Game.Battle.Builder.BuilderGridWall _wallGrid;
        private global::Assets.Core.Game.Battle.Builder.BuilderCellCoords _lastStart;
        private global::Assets.Core.Game.Battle.Builder.BuilderCellCoords _checkedCell;
        private global::Assets.Core.Game.Battle.Builder.BuilderCellCoords _lastBuiltCell;
        private int _buildDirection;
        // PORTED_RVA: 0x4c15230
        public override global::System.Action OnChange { get; set; }
        // PORTED_RVA: 0x4c15240
        protected override global::UnityEngine.Transform ParentTransform { get; set; }

        // PORTED_RVA: 0x4c15250
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Builder.BuilderController builderController, global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
        {
            base.Init(manager, builderController, locationModel, locationController, parentGrid);
            _wallGrid = (global::Assets.Core.Game.Battle.Builder.BuilderGridWall)parentGrid;
            ParentTransform = BuilderController.BuilderContainer.WallDecorTransform;
            SetSelectable(_ => global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType.Show, new global::System.Collections.Generic.HashSet<string>());
        }

        // PORTED_RVA: 0x4c15458
        public override global::Assets.Core.Game.Battle.Builder.BuilderCellCoords ClampCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _wallGrid.ClampCellCoords(cellCoords);
        }

        // PORTED_RVA: 0x4c15478
        public override bool CheckCellCoordsInBorders(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _wallGrid.CheckCellCoordsInBorders(cellCoords);
        }

        // PORTED_RVA: 0x4c15498
        public override global::UnityEngine.Quaternion GetGridCellRotation(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _wallGrid.GetGridCellRotation(cellCoords);
        }

        // PORTED_RVA: 0x4c154b8
        public bool CheckCellBorder(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _wallGrid.CheckCellBorder(cellCoords);
        }

        // PORTED_RVA: 0x4c154cc
        protected override global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.IBuildingGridHelper GetHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid)
        {
            return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.WallDecorGridHelper(locationModel, parentGrid);
        }

        // PORTED_RVA: 0x4c15538
        public override void AddStructure(global::Assets.Core.Models.Builder.Building.IBuilding model, global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords, int rotationIndex = 0)
        {
            if (GridContainsElement(cellCoords))
            {
                return;
            }

            global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase structure = BuilderController.InstantiateStructure(structureView, ParentTransform, model);
            structure.Attach(model);
            LocationController.ObjectsCollection.AddToMain(model, structure);
            global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer container = structure.Container;
            container.RotatorController.SetRotation(GetGridCellRotation(cellCoords).eulerAngles.y, true);
            container.SelectorCollider.enabled = false;
            structure.SetPosition(GetGridCellPosition(cellCoords));
            GridAddElement(cellCoords, structure);
            _lastBuiltCell = cellCoords;
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c156b8
        public override bool CheckAvailable(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords, bool checkFree = false, global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> currentCellCoords = null)
        {
            bool isSameCell = currentCellCoords.HasValue && Key(cellCoords) == Key(currentCellCoords.Value);
            if (!CheckCellCoordsInBorders(cellCoords))
            {
                return false;
            }

            if (BuilderController.LocationModel.BuilderModel.IsWallCellDisabled(cellCoords.X, cellCoords.Z))
            {
                return false;
            }

            if (!_wallGrid.GridContainsElement(cellCoords))
            {
                return false;
            }

            return isSameCell || !checkFree || !GridContainsElement(cellCoords);
        }

        // PORTED_RVA: 0x4c15870
        public override global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> GetFreeCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            if (_buildDirection == 0)
            {
                _buildDirection = 1;
            }

            global::System.ValueTuple<int, int>[] availableCoords = global::System.Linq.Enumerable.ToArray(
                global::System.Linq.Enumerable.Where(_wallGrid.Grid.Keys, coords => CheckAvailable(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(coords.Item1, coords.Item2), true, null))
            );
            global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> result = global::Assets.Core.Game.Battle.Builder.WallsPlaceFindingHelper.FindNextPlace(startCellCoords, _lastStart, _checkedCell, _buildDirection, availableCoords, _wallGrid.BordersFromParent);
            _lastStart = startCellCoords;
            if (result.HasValue)
            {
                _checkedCell = result.Value;
                _buildDirection = global::Assets.Core.Game.Battle.Builder.WallsPlaceFindingHelper.CalcNewBuildDirection(_lastBuiltCell, result.Value, availableCoords);
            }

            return result;
        }

        // PORTED_RVA: 0x4c15a74
        public override global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>> GetSuitableCellCoordsAndRotation(global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            if (_buildDirection == 0)
            {
                _buildDirection = 1;
            }

            global::System.ValueTuple<int, int>[] availableCoords = global::System.Linq.Enumerable.ToArray(
                global::System.Linq.Enumerable.Where(_wallGrid.Grid.Keys, coords => CheckAvailable(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(coords.Item1, coords.Item2), true, null) && CheckPlace(coords.Item1, coords.Item2) && CheckWall(structureView, coords.Item1, coords.Item2))
            );
            global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> result = global::Assets.Core.Game.Battle.Builder.WallsPlaceFindingHelper.FindNextPlace(startCellCoords, _lastStart, _checkedCell, _buildDirection, availableCoords, _wallGrid.BordersFromParent);
            _lastStart = startCellCoords;
            if (!result.HasValue)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(global::Models.Unit.Unit.unit);
            }

            _checkedCell = result.Value;
            _buildDirection = global::Assets.Core.Game.Battle.Builder.WallsPlaceFindingHelper.CalcNewBuildDirection(_lastBuiltCell, result.Value, availableCoords);
            return new global::Framework.Legacy.Core.Either.Right<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(new global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>(_checkedCell, 0));
        }

        // PORTED_RVA: 0x4c15d8c
        private bool CheckPlace(int x, int y)
        {
            return BuilderController.LocationModel.BuilderModel.CheckWallDecorPlace(x, y, null)
                && BuilderController.LocationModel.BuilderModel.CheckFurnitureNearbyWallDecor(x, y);
        }

        // PORTED_RVA: 0x4c15ef0
        private bool CheckWall(global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, int x, int y)
        {
            BuilderController.LocationModel.BuilderModel.TryGetWallModel(x, y, out global::Assets.Core.Models.Builder.Building.IGradableBuilding wall);
            return Manager.References.BuilderFurnitures[structureView.BaseStucture].WallChecker.Check(wall);
        }

        // PORTED_RVA: 0x4c0be24
        public BuilderGridWallDecor()
        {
        }
    }
}
