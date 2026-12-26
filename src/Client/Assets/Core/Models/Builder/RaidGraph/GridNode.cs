// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.GridNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Core.Models.Typed;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class GridNode
    {
        private const int _unPaintedColor = -1;

        // PORTED_RVA: 0x5ec4ed0
        // PORTED_RVA: 0x5ec4f9c
        public event global::System.Action<global::Assets.Core.Models.Builder.RaidGraph.GridNode> ColorChanged;

        public global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel FoundationCellModel
        {
            // PORTED_RVA: 0x5ec505c
            get;
        }

        public int Color
        {
            // PORTED_RVA: 0x5ec505c
            get;
            // PORTED_RVA: 0x5ec5060
            private set;
        }

        public bool IsPainted
        {
            // PORTED_RVA: 0x5ec5064
            get => Color != _unPaintedColor;
        }

        public bool HasFuniture
        {
            // PORTED_RVA: 0x5ec5074
            get => FurnitureBuilding != null;
        }

        public global::Assets.Core.Models.Builder.Building.IFurnitureBuilding FurnitureBuilding
        {
            // PORTED_RVA: 0x5ec5084
            get;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding LootableBuilding
        {
            // PORTED_RVA: 0x5ec508c
            get;
        }

        public int X
        {
            // PORTED_RVA: 0x5ec5094
            get;
        }

        public int Z
        {
            // PORTED_RVA: 0x5ec509c
            get;
        }

        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> Neighbours
        {
            // PORTED_RVA: 0x5ec50a4
            get;
        }

        public int SpaceIndex
        {
            // PORTED_RVA: 0x5ec50ac
            get => X + Z * 1000;
        }

        // PORTED_RVA: 0x5ec50bc
        public GridNode(global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel foundationCellModel, int x, int z, global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furnitureBuilding = null)
        {
            Color = _unPaintedColor;
            FoundationCellModel = foundationCellModel;
            X = x;
            Z = z;
            FurnitureBuilding = furnitureBuilding;
            LootableBuilding = GetLootableBuilding(FurnitureBuilding);
            Neighbours = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
        }

        // PORTED_RVA: 0x5ec51ac
        private global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding GetLootableBuilding(global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furnitureBuilding)
        {
            if (furnitureBuilding == null)
            {
                return null;
            }
            return global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding>(((ITyped)furnitureBuilding.Description).Type, furnitureBuilding);
        }

        // PORTED_RVA: 0x5ec53a8
        private void SetColor(int color)
        {
            Color = color;
            ColorChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x5ec53d0
        public void AddNeighbour(global::Assets.Core.Models.Builder.RaidGraph.GridNode node)
        {
            Neighbours.Add(node);
        }

        // PORTED_RVA: 0x5ec5428
        public void PaintNeighbours(int color, global::Assets.Core.Models.Builder.RaidGraph.CheckTransition checkTransition)
        {
            SetColor(color);
            foreach (var neighbour in Neighbours)
            {
                if (checkTransition(this, neighbour))
                {
                    neighbour.PaintNeighbours(color, checkTransition);
                }
            }
        }

        // PORTED_RVA: 0x5ec55c4
        public global::UnityEngine.Vector3 GetWorldPosition(global::Assets.Core.Models.Location.LocationDescription locationDescription)
        {
            return locationDescription.GridPointToReal(Z, X);
        }

        // PORTED_RVA: 0x5ebc008
        public global::UnityEngine.Vector3 GetWorldPosition(global::Assets.Core.Models.Location.LocationDescription locationDescription, float cellGridSize)
        {
            return locationDescription.GridPointToReal(Z, X, cellGridSize);
        }

        // PORTED_RVA: 0x5ec55e4
        public bool ContainsPosition(global::Assets.Core.Models.Users.LocationModel locationModel, global::UnityEngine.Vector3 position)
        {
            var bounds = new global::UnityEngine.Bounds(GetWorldPosition(locationModel.Description), global::UnityEngine.Vector3.one * 2f);
            return bounds.Contains(new global::UnityEngine.Vector3(position.x, 0f, position.z));
        }

        // PORTED_RVA: 0x5ec56bc
        public global::UnityEngine.Vector3 GetWorldCenterPosition(global::Assets.Core.Models.Users.LocationModel locationModel)
        {
            return GetWorldPosition(locationModel.Description);
        }

        // PORTED_RVA: 0x5ec0d10
        public void DrawDebugBound(global::Assets.Core.Models.Location.LocationDescription locationDescription, global::UnityEngine.Color color, float debugDuration = 10f, float boundModifier = 1f)
        {
            var bounds = new global::UnityEngine.Bounds(GetWorldPosition(locationDescription), global::UnityEngine.Vector3.one * 2f);
            float x1 = bounds.center.x + bounds.extents.z * boundModifier;
            float x2 = bounds.center.x - bounds.extents.z * boundModifier;
            float z1 = bounds.center.z + bounds.extents.x * boundModifier;
            float z2 = bounds.center.z - bounds.extents.x * boundModifier;
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x2, 1f, z2), new global::UnityEngine.Vector3(x1, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z2), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z1), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x1, 1f, z2), new global::UnityEngine.Vector3(x1, 1f, z1), color, debugDuration);
            global::UnityEngine.Debug.DrawLine(new global::UnityEngine.Vector3(x2, 1f, z2), new global::UnityEngine.Vector3(x2, 1f, z1), color, debugDuration);
        }

        // PORTED_RVA: 0x5ec56d0
        public global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding> GetWalls(global::Assets.Core.Models.Builder.RaidGraph.RaidGrid raidGrid, global::Assets.Core.Models.Builder.IBuilderModel builderModel)
        {
            var walls = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Building.IGradableBuilding>();
            foreach (var neighbour in Neighbours)
            {
                var wallCell = global::Assets.Core.Models.Builder.RaidGraph.GridTransition.GetWallCell(this, neighbour, builderModel, raidGrid.EmptyCell).Item1;
                if (wallCell != raidGrid.EmptyCell)
                {
                    walls.Add(builderModel.Walls[wallCell.Item.Index]);
                }
            }
            return walls;
        }

        // PORTED_RVA: 0x5ec5e48
        public bool HasPickupCar()
        {
            if ((uint)Z < 4u)
            {
                return (uint)(X - 3) < 2u;
            }
            return false;
        }

        // PORTED_RVA: 0x5ec5e70
        public void Clear()
        {
            Neighbours.Clear();
            ColorChanged = null;
        }
    }
}
