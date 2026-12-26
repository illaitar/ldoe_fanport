// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridWall
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder.BuilderGridHelpers;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderGridWall : BuilderGrid
    {
        private readonly List<(int, int)> _availableFromParent;
        private readonly List<(int, int)> _bordersFromParent;
        private BuilderCellCoords _lastStart;
        private BuilderCellCoords _checkedCell;
        private BuilderCellCoords _lastBuiltCell;
        private int _buildDirection;

        // PORTED_RVA: 0x4c13c10
        // PORTED_RVA: 0x4c13c18
        public override Action OnChange { get; set; }

        // PORTED_RVA: 0x4c13c20
        public List<(int, int)> BordersFromParent => _bordersFromParent;

        // PORTED_RVA: 0x4c13c28
        // PORTED_RVA: 0x4c13c30
        protected override Transform ParentTransform { get; set; }

        // PORTED_RVA: 0x4c13c38
        public override void Init(GameManager manager, BuilderController builderController, LocationModel locationModel, LocationController locationController, BuilderGrid parentGrid = null)
        {
            base.Init(manager, builderController, locationModel, locationController, parentGrid);
            if (ParentGrid != null)
            {
                ParentGrid.OnChange = UpdateParentGridInfo;
            }

            ParentTransform = BuilderController.BuilderContainer.WallsTransform;
            SetSelectable(_ => SelectableType.Show, new HashSet<string>());
        }

        // PORTED_RVA: 0x4c13e30
        protected override IBuildingGridHelper GetHelper(LocationModel locationModel, BuilderGrid parentGrid)
        {
            return new WallGridHelper(locationModel, parentGrid);
        }

        // PORTED_RVA: 0x4c13e9c
        public override void AddStructure(IBuilding model, StructureView structureView, BuilderCellCoords cellCoords, int rotationIndex = 0)
        {
            if (GridContainsElement(cellCoords))
            {
                return;
            }

            var controller = BuilderController.InstantiateStructure(structureView, ParentTransform, model);
            controller.Attach(model);
            LocationController.ObjectsCollection.AddToMain(model, controller);
            var container = controller.Container;
            container.RotatorController.SetRotation(GetGridCellRotation(cellCoords).eulerAngles.y, true, 5f);
            container.SelectorCollider.enabled = false;
            controller.SetPosition(GetGridCellPosition(cellCoords));
            GridAddElement(cellCoords, controller);

            if (container.HatchController != null)
            {
                container.HatchController.SetLocked(!LocationController.LocationModel.Description.IsHomeBuilder);
            }

            UpdateLastBuiltCell(cellCoords);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c140bc
        public override BuilderCellCoords? GetFreeCellCoords(BuilderCellCoords startCellCoords)
        {
            if (_buildDirection == 0)
            {
                _buildDirection = 1;
            }

            var freeCells = _availableFromParent
                .Where(coords => CheckAvailable(new BuilderCellCoords(coords.Item1, coords.Item2), true))
                .ToArray();

            var result = WallsPlaceFindingHelper.FindNextPlace(startCellCoords, _lastStart, _checkedCell, _buildDirection, freeCells, _bordersFromParent);
            _lastStart = startCellCoords;
            if (result.HasValue)
            {
                _checkedCell = result.Value;
                _buildDirection = WallsPlaceFindingHelper.CalcNewBuildDirection(_lastBuiltCell, _checkedCell, freeCells);
            }

            return result;
        }

        // PORTED_RVA: 0x4c14288
        public override IEither<Unit, (BuilderCellCoords, int)> GetSuitableCellCoordsAndRotation(StructureView structureView, BuilderCellCoords startCellCoords)
        {
            if (_buildDirection == 0)
            {
                _buildDirection = 1;
            }

            var suitableCells = _availableFromParent
                .Where(coords =>
                    CheckAvailable(new BuilderCellCoords(coords.Item1, coords.Item2), true) &&
                    CheckFoundation(structureView, coords.Item1, coords.Item2) &&
                    CheckFurniture(coords.Item1, coords.Item2))
                .ToArray();

            var result = WallsPlaceFindingHelper.FindNextPlace(startCellCoords, _lastStart, _checkedCell, _buildDirection, suitableCells, _bordersFromParent);
            _lastStart = startCellCoords;
            if (!result.HasValue)
            {
                return new Left<Unit, (BuilderCellCoords, int)>(Unit.unit);
            }

            _checkedCell = result.Value;
            _buildDirection = WallsPlaceFindingHelper.CalcNewBuildDirection(_lastBuiltCell, _checkedCell, suitableCells);
            return new Right<Unit, (BuilderCellCoords, int)>((_checkedCell, 0));
        }

        // PORTED_RVA: 0x4c1456c
        public override BuilderCellCoords ClampCellCoords(BuilderCellCoords cellCoords)
        {
            return new BuilderCellCoords(
                Mathf.Clamp(cellCoords.X, 0, GridSizeX - 2),
                Mathf.Clamp(cellCoords.Z, 0, GridSizeZ - 2));
        }

        // PORTED_RVA: 0x4c145e0
        public override bool CheckCellCoordsInBorders(BuilderCellCoords cellCoords)
        {
            return cellCoords.X >= 0 && cellCoords.Z >= 0 && cellCoords.X <= GridSizeX - 1 && cellCoords.Z <= GridSizeZ - 1;
        }

        // PORTED_RVA: 0x4c1463c
        public override Quaternion GetGridCellRotation(BuilderCellCoords cellCoords)
        {
            return Quaternion.Euler(0f, 90 - (cellCoords.Z + 1) % 2 * 90, 0f);
        }

        // PORTED_RVA: 0x4c14694
        public override bool CheckAvailable(BuilderCellCoords cellCoords, bool checkFree = false, BuilderCellCoords? currentCellCoords = null)
        {
            if (!CheckCellCoordsInBorders(cellCoords))
            {
                return false;
            }

            if (BuilderController.LocationModel.BuilderModel.IsWallCellDisabled(cellCoords.X, cellCoords.Z))
            {
                return false;
            }

            if (!CheckCellAvailable(cellCoords))
            {
                return false;
            }

            return !checkFree || !GridContainsElement(cellCoords);
        }

        // PORTED_RVA: 0x4c1481c
        private bool CheckFoundation(StructureView structureView, int x, int y)
        {
            var builderModel = BuilderController.LocationModel.BuilderModel;
            int gradeIndex = structureView.GetStructureGrade(Manager.References);
            var grade = Manager.References.BuilderWalls[structureView.BaseStucture].Grades[gradeIndex];
            return builderModel.CheckWallFoundationRequirement(x, y, grade);
        }

        // PORTED_RVA: 0x4c14a48
        private bool CheckFurniture(int x, int y)
        {
            return BuilderController.LocationModel.BuilderModel.CheckWallFurnitureRequirement(x, y);
        }

        // PORTED_RVA: 0x4c147b8
        private bool CheckCellAvailable(BuilderCellCoords cellCoords)
        {
            return _availableFromParent.Contains(Key(cellCoords));
        }

        // PORTED_RVA: 0x4c14b14
        public bool CheckCellBorder(BuilderCellCoords cellCoords)
        {
            return _bordersFromParent.Contains(Key(cellCoords));
        }

        // PORTED_RVA: 0x4c14b78
        private void UpdateParentGridInfo()
        {
            _availableFromParent.Clear();
            _bordersFromParent.Clear();

            foreach (var pair in ParentGrid.Grid)
            {
                var parentCoords = new BuilderCellCoords(pair.Key.Item1, pair.Key.Item2);
                for (int side = 0; side < 4; side++)
                {
                    var wallKey = Key(GetWallCoords(parentCoords, side));
                    if (!_availableFromParent.Contains(wallKey))
                    {
                        _availableFromParent.Add(wallKey);
                    }

                    var nearParentCoords = GetNearParentCoords(parentCoords, side);
                    if (!ParentGrid.Grid.ContainsKey(ParentGrid.Key(nearParentCoords)))
                    {
                        if (!_bordersFromParent.Contains(wallKey))
                        {
                            _bordersFromParent.Add(wallKey);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c14f1c
        public static BuilderCellCoords GetWallCoords(BuilderCellCoords foundationCoords, int side)
        {
            switch (side)
            {
                case 0:
                    return new BuilderCellCoords(foundationCoords.X * 2 + 1, foundationCoords.Z * 2 + 2);
                case 1:
                    return new BuilderCellCoords(foundationCoords.X * 2 + 2, foundationCoords.Z * 2 + 1);
                case 2:
                    return new BuilderCellCoords(foundationCoords.X * 2 + 1, foundationCoords.Z * 2);
                case 3:
                    return new BuilderCellCoords(foundationCoords.X * 2, foundationCoords.Z * 2 + 1);
                default:
                    throw new Exception();
            }
        }

        // PORTED_RVA: 0x4c14ff4
        private BuilderCellCoords GetNearParentCoords(BuilderCellCoords parentCoords, int side)
        {
            switch (side)
            {
                case 0:
                    return new BuilderCellCoords(parentCoords.X, parentCoords.Z + 1);
                case 1:
                    return new BuilderCellCoords(parentCoords.X + 1, parentCoords.Z);
                case 2:
                    return new BuilderCellCoords(parentCoords.X, parentCoords.Z - 1);
                case 3:
                    return new BuilderCellCoords(parentCoords.X - 1, parentCoords.Z);
                default:
                    throw new Exception();
            }
        }

        // PORTED_RVA: 0x4c150b0
        private void UpdateLastBuiltCell(BuilderCellCoords coords)
        {
            _lastBuiltCell = coords;
        }

        // PORTED_RVA: 0x4c0bd78
        public BuilderGridWall()
        {
            _availableFromParent = new List<(int, int)>();
            _bordersFromParent = new List<(int, int)>();
        }
    }
}
