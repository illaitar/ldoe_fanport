// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderGridFoundation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderGridFoundation : global::Assets.Core.Game.Battle.Builder.BuilderGrid
    {
        private readonly string _defaultFoundationId;
        // PORTED_RVA: 0x4c10f50
        public override global::System.Action OnChange { get; set; }
        // PORTED_RVA: 0x4c10f60
        protected override global::UnityEngine.Transform ParentTransform { get; set; }

        // PORTED_RVA: 0x4c0bd48
        public BuilderGridFoundation(string defaultFoundationId)
        {
            _defaultFoundationId = defaultFoundationId;
        }

        // PORTED_RVA: 0x4c10f70
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Builder.BuilderController builderController, global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid = null)
        {
            base.Init(manager, builderController, locationModel, locationController, parentGrid);
            ParentTransform = BuilderController.BuilderContainer.FoundationsTransform;
            SetSelectable(_ => global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType.Show, new global::System.Collections.Generic.HashSet<string>());
        }

        // PORTED_RVA: 0x4c110f0
        protected override global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.IBuildingGridHelper GetHelper(global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.Builder.BuilderGrid parentGrid)
        {
            return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FoundationGridHelper(locationModel.Description, parentGrid);
        }

        // PORTED_RVA: 0x4c11160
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
            container.RotatorController.SetRotation((cellCoords.X + cellCoords.Z) % 2 * 90, true);
            container.SelectorCollider.enabled = false;
            structure.SetPosition(GetGridCellPosition(cellCoords));
            GridAddElement(cellCoords, structure);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x4c11e00
        public override global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> GetFreeCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            return SpiralCheck(ClampCellCoords(startCellCoords), GridSizeX, GridSizeZ);
        }

        // PORTED_RVA: 0x4c12020
        public override global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>> GetSuitableCellCoordsAndRotation(global::Assets.Core.Models.Builder.Building.Views.StructureView structureView, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCellCoords)
        {
            global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> freeCellCoords = GetFreeCellCoords(startCellCoords);
            if (!freeCellCoords.HasValue)
            {
                return new global::Framework.Legacy.Core.Either.Left<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(global::Models.Unit.Unit.unit);
            }

            return new global::Framework.Legacy.Core.Either.Right<global::Models.Unit.Unit, global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>>(new global::System.ValueTuple<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords, int>(freeCellCoords.Value, 0));
        }

        // PORTED_RVA: 0x4c12180
        public override global::Assets.Core.Game.Battle.Builder.BuilderCellCoords ClampCellCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(
                global::UnityEngine.Mathf.Clamp(cellCoords.X, 0, GridSizeX - 1),
                global::UnityEngine.Mathf.Clamp(cellCoords.Z, 0, GridSizeZ - 1)
            );
        }

        // PORTED_RVA: 0x4c121f4
        public override bool CheckCellCoordsInBorders(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return cellCoords.X >= 0 && cellCoords.X <= GridSizeX - 1 && cellCoords.Z >= 0 && cellCoords.Z <= GridSizeZ - 1;
        }

        // PORTED_RVA: 0x4c12250
        public override global::UnityEngine.Quaternion GetGridCellRotation(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return global::UnityEngine.Quaternion.Euler(0f, (cellCoords.X + cellCoords.Z) % 2 * 90, 0f);
        }

        // PORTED_RVA: 0x4c122a8
        public override bool CheckAvailable(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords, bool checkFree = false, global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> currentCellCoords = null)
        {
            if (!CheckCellCoordsInBorders(cellCoords))
            {
                return false;
            }

            if (BuilderController.LocationModel.BuilderModel.IsCellDisabled(cellCoords.X, cellCoords.Z))
            {
                return false;
            }

            if (checkFree)
            {
                return !GridContainsElement(cellCoords);
            }

            return true;
        }

        // PORTED_RVA: 0x4c11e58
        private global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> SpiralCheck(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords start, int width, int height)
        {
            int maxSide = width * 2 > height * 2 ? width * 2 : height * 2;
            int maxSteps = maxSide * maxSide;
            int x = 0;
            int z = 0;
            int dx = -1;
            int dz = 0;
            for (int i = 0; i < maxSteps; i++)
            {
                if (z <= height && -height <= z && -width <= x && x <= width)
                {
                    global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(start.X + x, start.Z + z);
                    if (CheckAvailable(coords, true, null) && !LocationController.BlockedSlots.CheckSlot(coords))
                    {
                        return coords;
                    }
                }

                if (z == x || (z < 0 && z == -x) || (z > 0 && z == 1 - x))
                {
                    int tmp = -dx;
                    dx = dz;
                    dz = tmp;
                }

                x += dx;
                z += dz;
            }

            return null;
        }
    }
}
