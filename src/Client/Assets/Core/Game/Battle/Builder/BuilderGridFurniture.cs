// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridFurniture
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderGridFurniture : global::Assets.Core.Game.Battle.Builder.BuilderGrid
    {
        // PORTED_RVA: 0x4c12438
        public override global::System.Action OnChange { get; set; }
        // PORTED_RVA: 0x4c12448
        protected override global::UnityEngine.Transform ParentTransform { get; set; }

        // PORTED_RVA: 0x4c12458
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Builder.BuilderController builderController, global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
        {
            base.Init(manager, builderController, locationModel, locationController, parentGrid);
            ParentTransform = BuilderController.BuilderContainer.FurnitureTransform;
            SetSelectable(_ => global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType.Show, new global::System.Collections.Generic.HashSet<string>());
        }

        // PORTED_RVA: 0x4c125d8
        protected override global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.IBuildingGridHelper GetHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid)
        {
            return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FurnitureGridHelper(locationModel, parentGrid);
        }

        // PORTED_RVA: 0x4c12644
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
            container.RotationIndex = rotationIndex;
            container.RotatorController.SetRotation(global::Assets.Core.Game.Battle.Builder.BuilderController.GetStructureRotation(container, rotationIndex).eulerAngles.y, true);
            container.SelectorCollider.enabled = false;
            structure.SetPosition(GetGridCellPosition(cellCoords));
            if (container.InstantiateDefaultMaterial)
            {
                container.DefaultMaterial = global::UnityEngine.Object.Instantiate(container.DefaultMaterial);
                foreach (global::UnityEngine.Renderer renderer in container.Renderers)
                {
                    renderer.sharedMaterial = container.DefaultMaterial;
                }
            }

            GridAddElement(cellCoords, structure);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c1296c
        public override global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> GetFreeCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            return SpiralCheck(ClampCellCoords(startCellCoords), GridSizeX * 2, GridSizeZ * 2);
        }

        // PORTED_RVA: 0x4c12d0c
        public override global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>> GetSuitableCellCoordsAndRotation(global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            foreach (global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords in GetAllCoordsBySpiral(startCellCoords, GridSizeX * 2, GridSizeZ * 2))
            {
                if (CheckAvailable(coords, true, null) && IsItSuitablePlace(structureView, coords, out int rotationIndex))
                {
                    return new global::Framework.Legacy.Core.Either.Right<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(new global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>(coords, rotationIndex));
                }
            }

            return new global::Framework.Legacy.Core.Either.Left<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(global::Models.Unit.Unit.unit);
        }

        // PORTED_RVA: 0x4c13608
        public override global::Assets.Core.Game.Battle.Builder.BuilderCellCoords ClampCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(
                global::UnityEngine.Mathf.Clamp(cellCoords.X, 0, GridSizeX - 1),
                global::UnityEngine.Mathf.Clamp(cellCoords.Z, 0, GridSizeZ - 1)
            );
        }

        // PORTED_RVA: 0x4c1367c
        public override bool CheckCellCoordsInBorders(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return cellCoords.X >= 0 && cellCoords.X <= GridSizeX - 1 && cellCoords.Z >= 0 && cellCoords.Z <= GridSizeZ - 1;
        }

        // PORTED_RVA: 0x4c136d8
        public override global::UnityEngine.Quaternion GetGridCellRotation(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return global::UnityEngine.Quaternion.identity;
        }

        // PORTED_RVA: 0x4c1371c
        public override bool CheckAvailable(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords, bool needCheckFreeSpace = false, global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> currentCellCoords = null)
        {
            bool isSameCell = currentCellCoords.HasValue && Key(cellCoords) == Key(currentCellCoords.Value);
            bool isFree = !needCheckFreeSpace || isSameCell || !GridContainsElement(cellCoords);
            bool isEnabled = !needCheckFreeSpace || !BuilderController.LocationModel.BuilderModel.IsCellDisabled(cellCoords.X, cellCoords.Z);
            return CheckCellCoordsInBorders(cellCoords) && isFree && isEnabled;
        }

        // PORTED_RVA: 0x4c129c4
        private global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> SpiralCheck(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords start, int width, int height)
        {
            foreach (global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords in GetAllCoordsBySpiral(start, width, height))
            {
                if (CheckAvailable(coords, true, null))
                {
                    return coords;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4c13114
        private global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> GetAllCoordsBySpiral(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords start, int width, int height)
        {
            int maxSide = width > height ? width : height;
            int maxSteps = maxSide * maxSide;
            int halfW = width / 2;
            int halfH = height / 2;
            int x = 0;
            int z = 0;
            int dx = -1;
            int dz = 0;
            for (int i = 0; i < maxSteps; i++)
            {
                if (-halfW <= x && x <= halfW && -halfH <= z && z <= halfH)
                {
                    yield return new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(start.X + x, start.Z + z);
                }

                if (z == x || (z < 0 && z + x == 0) || (z > 0 && z == 1 - x))
                {
                    int tmp = dx;
                    dx = dz;
                    dz = -tmp;
                }

                x += dx;
                z += dz;
            }
        }

        // PORTED_RVA: 0x4c1319c
        private bool IsItSuitablePlace(global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords, out int rotationIndex)
        {
            global::Assets.Core.Models.Builder.IBuilderModel builderModel = BuilderController.LocationModel.BuilderModel;
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddLong("x", coords.X);
            args.AddLong("y", coords.Z);
            rotationIndex = 0;
            for (int i = 0; i < structureView.NumberOfRotates; i++)
            {
                global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription description = Manager.References.BuilderFurnitures[structureView.BaseStucture];
                global::UnityEngine.RectInt rect = description.CalcNecessaryPlace(coords.X, coords.Z, i);
                if (builderModel.CheckFurnitureRectFoundationLevel(rect, description) &&
                    builderModel.CheckFurnitureRectPlace(rect, null) &&
                    builderModel.CheckWallsDecorNearbyFurnitureRect(rect, description) &&
                    description.RoomRequirement.Check(Manager.Player, args))
                {
                    rotationIndex = i;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4c0be2c
        public BuilderGridFurniture()
        {
        }
    }
}
