// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGrid
using System;
using System.Collections.Generic;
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
    public abstract class BuilderGrid
    {
        protected GameManager Manager;
        protected BuilderController BuilderController;
        protected LocationController LocationController;
        private IBuildingGridHelper _helper;
        private bool _inited;

        public abstract Action OnChange { get; set; }

        // PORTED_RVA: 0x4c0f864
        public BuilderGrid ParentGrid => _helper.ParentGrid;

        // PORTED_RVA: 0x4c0f904
        public int CellSize => _helper.CellSize;

        // PORTED_RVA: 0x4c0f9a8
        public int GridSizeX => _helper.GridSizeX;

        // PORTED_RVA: 0x4c0fa4c
        public int GridSizeZ => _helper.GridSizeZ;

        // PORTED_RVA: 0x4c0faf0
        // PORTED_RVA: 0x4c0faf8
        public Dictionary<(int, int), BuilderStructureControllerBase> Grid { get; protected set; }

        protected abstract Transform ParentTransform { get; set; }

        // PORTED_RVA: 0x4c0fb00
        public virtual void Init(GameManager manager, BuilderController builderController, LocationModel locationModel, LocationController locationController, BuilderGrid parentGrid = null)
        {
            _inited = true;
            Manager = manager;
            BuilderController = builderController;
            LocationController = locationController;
            Grid = new Dictionary<(int, int), BuilderStructureControllerBase>();
            _helper = GetHelper(locationModel, parentGrid);
        }

        protected abstract IBuildingGridHelper GetHelper(LocationModel locationModel, BuilderGrid parentGrid);

        public abstract void AddStructure(IBuilding model, StructureView structureView, BuilderCellCoords cellCoords, int rotationIndex = 0);

        // PORTED_RVA: 0x4c0fc00
        public virtual void MoveStructure(BuilderCellCoords cellCoordsFrom, BuilderCellCoords cellCoordsTo)
        {
            if (!GridContainsElement(cellCoordsFrom) || GridContainsElement(cellCoordsTo))
            {
                return;
            }

            var element = GridGetElement(cellCoordsFrom);
            element.Container.Transform.position = GetGridCellPosition(cellCoordsTo);
            GridRemoveElement(cellCoordsFrom);
            GridAddElement(cellCoordsTo, element);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c0ff90
        public static (int, int) GetRoofGridKeyByFurnitureCoords(BuilderCellCoords coords, BuilderGridWall builderGridWall)
        {
            return (Math.Min(coords.X * 2 + 1, builderGridWall.GridSizeX), Math.Min(coords.Z * 2 + 1, builderGridWall.GridSizeZ));
        }

        // PORTED_RVA: 0x4c10068
        public void RemoveStructure(BuilderCellCoords cellCoords, bool useSfx = false)
        {
            if (!GridContainsElement(cellCoords))
            {
                return;
            }

            var element = GridGetElement(cellCoords);
            LocationController.ObjectsCollection.RemoveFromMain(element.Building);
            element.DestroyObject(useSfx);
            GridRemoveElement(cellCoords);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c102b4
        public virtual BuilderStructureControllerBase GetBuilderStructure(BuilderCellCoords cellCoords)
        {
            if (!CheckCellCoordsInBorders(cellCoords))
            {
                return null;
            }

            return GridGetElement(cellCoords);
        }

        // PORTED_RVA: 0x4c102fc
        public BuilderCellCoords GetGridCellCoords(Vector3 groundPosition)
        {
            return _helper.GetGridCellCoords(groundPosition);
        }

        // PORTED_RVA: 0x4c103c8
        public BuilderCellCoords? GetDirectCellCoords(BuilderCellCoords startCellCoords, bool needCheckFreeSpace, BuilderCellCoords? currentCellCoords = null)
        {
            if (CheckAvailable(startCellCoords, needCheckFreeSpace, currentCellCoords))
            {
                return startCellCoords;
            }

            return null;
        }

        public abstract BuilderCellCoords? GetFreeCellCoords(BuilderCellCoords startCellCoords);

        public abstract IEither<Unit, (BuilderCellCoords, int)> GetSuitableCellCoordsAndRotation(StructureView structureView, BuilderCellCoords startCellCoords);

        public abstract BuilderCellCoords ClampCellCoords(BuilderCellCoords cellCoords);

        public abstract bool CheckCellCoordsInBorders(BuilderCellCoords cellCoords);

        // PORTED_RVA: 0x4c0fdc4
        public Vector3 GetGridCellPosition(BuilderCellCoords cellCoords)
        {
            return _helper.GetGridCellPosition(cellCoords);
        }

        public abstract Quaternion GetGridCellRotation(BuilderCellCoords cellCoords);

        public abstract bool CheckAvailable(BuilderCellCoords cellCoords, bool checkFree = false, BuilderCellCoords? currentCellCoords = null);

        // PORTED_RVA: 0x4c10478
        public void SetSelectable(Func<string, SelectableType> selectableRule, HashSet<string> buildingFilterList)
        {
            foreach (var structure in Grid.Values)
            {
                if (buildingFilterList != null && buildingFilterList.Count > 0 && !buildingFilterList.Contains(structure.Building.Description.Id))
                {
                    continue;
                }

                if (!structure.CanBeSelected())
                {
                    if (structure.Container.SchemeObject != null)
                    {
                        structure.Container.SchemeObject.SetActive(false);
                    }

                    foreach (var renderer in structure.Container.Renderers)
                    {
                        renderer.gameObject.SetActive(true);
                        if (structure.Container.DefaultMaterial != null)
                        {
                            renderer.sharedMaterial = structure.Container.DefaultMaterial;
                        }
                    }

                    structure.SetTransparent(false);
                    structure.Container.SelectorCollider.TriggerCollider.enabled = false;
                    RegisterStructureReflectionRenderers(structure);
                }
                else
                {
                    switch (selectableRule(structure.Building.Description.Id))
                    {
                        case SelectableType.Hide:
                            structure.HideStructure();
                            break;
                        case SelectableType.Transparent:
                            structure.TransparentStructure();
                            break;
                        case SelectableType.Show:
                            structure.ShowStructure();
                            break;
                        default:
                            structure.HideStructure();
                            break;
                    }

                    if (structure is CollectionStructureController collection)
                    {
                        collection.UpdateView();
                        LocationController.LocationContainer.ReflectionController?.RegisterReflectionObjects(structure.gameObject);
                    }
                    else
                    {
                        RegisterStructureReflectionRenderers(structure);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c10cc4
        public (int, int) Key(BuilderCellCoords cellCoords)
        {
            return (cellCoords.X, cellCoords.Z);
        }

        // PORTED_RVA: 0x4c10b2c
        private void RegisterStructureReflectionRenderers(BuilderStructureControllerBase controller)
        {
            var reflectionController = LocationController.LocationContainer.ReflectionController;
            if (reflectionController == null)
            {
                return;
            }

            foreach (var renderer in controller.Container.Renderers)
            {
                reflectionController.RegisterReflectionRenderer(renderer);
            }
        }

        // PORTED_RVA: 0x4c0fed4
        protected void GridAddElement(BuilderCellCoords cellCoords, BuilderStructureControllerBase structureController)
        {
            Grid.Add(Key(cellCoords), structureController);
            LocationController.LocationContainer.ReflectionController?.RegisterReflectionObjects(structureController.gameObject);
        }

        // PORTED_RVA: 0x4c0fd48
        public BuilderStructureControllerBase GridGetElement(BuilderCellCoords cellCoords)
        {
            Grid.TryGetValue(Key(cellCoords), out var result);
            return result;
        }

        // PORTED_RVA: 0x4c0fe70
        private void GridRemoveElement(BuilderCellCoords cellCoords)
        {
            Grid.Remove(Key(cellCoords));
        }

        // PORTED_RVA: 0x4c0fce4
        public bool GridContainsElement(BuilderCellCoords cellCoords)
        {
            return Grid.ContainsKey(Key(cellCoords));
        }

        // PORTED_RVA: 0x4c10d28
        public bool GridContainsElement(int x, int z)
        {
            return Grid.ContainsKey((x, z));
        }

        // PORTED_RVA: 0x4c10dcc
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            if (Grid == null)
            {
                return;
            }

            foreach (var pair in Grid)
            {
                pair.Value.Dispose();
            }

            Grid.Clear();
        }

        // PORTED_RVA: 0x4c10f48
        protected BuilderGrid()
        {
        }
    }
}
