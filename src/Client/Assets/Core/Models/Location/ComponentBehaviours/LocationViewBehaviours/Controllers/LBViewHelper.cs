// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public static class LBViewHelper
    {
        private const int Up = 1;
        private const int Right = 10;
        private const int Down = 100;
        private const int Left = 1000;

        private static readonly Dictionary<int, PipeType> _pipeTypeTable;

        // PORTED_RVA: 0x5d26fc8
        static LBViewHelper()
        {
            _pipeTypeTable = new Dictionary<int, PipeType>
            {
                { 0, PipeType.Single },
                { Left, PipeType.HorizontalRight },
                { Right, PipeType.HorizontalLeft },
                { Left + Right, PipeType.HorizontalFull },
                { Up, PipeType.VerticalDown },
                { Down, PipeType.VerticalUp },
                { Up + Down, PipeType.VerticalFull },
                { Left + Up, PipeType.LeftUp },
                { Up + Right, PipeType.UpRight },
                { Right + Down, PipeType.RightDown },
                { Down + Left, PipeType.DownLeft },
                { Left + Right + Up, PipeType.HorizontalUp },
                { Left + Right + Down, PipeType.HorizontalDown },
                { Left + Up + Down, PipeType.VerticalLeft },
                { Right + Up + Down, PipeType.VerticalRight },
                { Up + Right + Down + Left, PipeType.Cross }
            };
        }

        // PORTED_RVA: 0x5d267cc
        public static Vector3 GetCellPosition(LocationDescription locationDescription, int cellIndex)
        {
            int x = cellIndex % locationDescription.GridSizeX;
            int z = cellIndex / locationDescription.GridSizeX;
            return GetPipeGridCellPosition(locationDescription, new BuilderCellCoords(x, z));
        }

        // PORTED_RVA: 0x5d26870
        public static int GetCellIndex(LocationDescription locationDescription, Vector3 position)
        {
            BuilderCellCoords coords = GetPipeGridCellCoords(locationDescription, position);
            return coords.X + locationDescription.GridSizeX * coords.Z;
        }

        // PORTED_RVA: 0x5d2691c
        public static int GetCellIndex(LocationDescription locationDescription, int gridCoordX, int gridCoordZ)
        {
            return gridCoordX + locationDescription.GridSizeX * gridCoordZ;
        }

        // PORTED_RVA: 0x5d26908
        public static BuilderCellCoords GetPipeGridCellCoords(LocationDescription locationDescription, Vector3 position)
        {
            return locationDescription.RealPointToGrid(position);
        }

        // PORTED_RVA: 0x5d26858
        public static Vector3 GetPipeGridCellPosition(LocationDescription locationDescription, BuilderCellCoords cellCoords)
        {
            return locationDescription.GridPointToReal(cellCoords.X, cellCoords.Z);
        }

        // PORTED_RVA: 0x5d26934
        public static PipeType GetPipeType(LocationDescription locationDescription, BuilderPipesLocationComponent pipesComponent, int cellIndex)
        {
            int width = locationDescription.GridSizeX;
            int height = locationDescription.GridSizeZ;
            int y = cellIndex / width;
            int x = cellIndex % width;

            int left = (x > 0 && pipesComponent.GetPipeStatus(cellIndex - 1) != PipeStatus.None) ? Left : 0;
            int right = (x < width - 1 && pipesComponent.GetPipeStatus(cellIndex + 1) != PipeStatus.None) ? Right : 0;
            int up = (y < height - 1 && pipesComponent.GetPipeStatus(cellIndex + width) != PipeStatus.None) ? Up : 0;
            int down = (y > 0 && pipesComponent.GetPipeStatus(cellIndex - width) != PipeStatus.None) ? Down : 0;

            return _pipeTypeTable[left + right + up + down];
        }

        // PORTED_RVA: 0x5d26bd8
        public static int ScreenPositionToCellIndex(BuilderController builder, LocationDescription locationDescription, Vector2 position)
        {
            Vector3 worldPoint = builder.GetScreenPointOnGround(position);
            BuilderCellCoords coords = GetPipeGridCellCoords(locationDescription, worldPoint);
            if (coords.X < locationDescription.GridSizeX && coords.Z < locationDescription.GridSizeZ)
            {
                return coords.X + locationDescription.GridSizeX * coords.Z;
            }
            return -1;
        }

        // PORTED_RVA: 0x5d26cb0
        public static int ScreenPositionToNearCellIndex(BuilderController builder, LocationDescription locationDescription, Vector2 position)
        {
            Vector3 worldPoint = builder.GetScreenPointOnGround(position);
            BuilderCellCoords coords = GetPipeGridCellCoords(locationDescription, worldPoint);
            int clampedX = Math.Max(0, Math.Min(coords.X, locationDescription.GridSizeX - 1));
            int clampedZ = Math.Max(0, Math.Min(coords.Z, locationDescription.GridSizeZ - 1));
            return clampedX + clampedZ * locationDescription.GridSizeX;
        }

        // PORTED_RVA: 0x5d26d98
        public static IEnumerable<int> GetNearCellsEnum(LocationDescription locationDescription, BuilderPipesLocationComponent pipesComponent, int cellIndex, PipeStatus status)
        {
            int width = locationDescription.GridSizeX;
            int height = locationDescription.GridSizeZ;
            int y = cellIndex / width;
            int x = cellIndex % width;

            bool hasLeft = x > 0 && pipesComponent.GetPipeStatus(cellIndex - 1) == status;
            bool hasRight = x < width - 1 && pipesComponent.GetPipeStatus(cellIndex + 1) == status;
            bool hasUp = y < height - 1 && pipesComponent.GetPipeStatus(cellIndex + width) == status;
            bool hasDown = y > 0 && pipesComponent.GetPipeStatus(cellIndex - width) == status;

            if (hasLeft)
            {
                yield return cellIndex - 1;
            }
            if (hasRight)
            {
                yield return cellIndex + 1;
            }
            if (hasUp)
            {
                yield return cellIndex + width;
            }
            if (hasDown)
            {
                yield return cellIndex - width;
            }
        }

        // PORTED_RVA: 0x5d26e80
        public static IEnumerable<int> GetRectIndentCellsEnum(LocationDescription locationDescription, BuilderPipesLocationComponent pipesComponent, int cellIndex, PipeStatus status, int indent)
        {
            int width = locationDescription.GridSizeX;
            int height = locationDescription.GridSizeZ;
            int y = cellIndex / width;
            int x = cellIndex % width;

            int minX = Math.Max(x - indent, 0);
            int maxX = Math.Min(x + indent, width);
            int minY = Math.Max(y - indent, 0);
            int maxY = Math.Min(y + indent, height);

            for (int i = minX; i < maxX; i++)
            {
                int bottom = i + width * minY;
                if (bottom != cellIndex && pipesComponent.GetPipeStatus(bottom) == status)
                {
                    yield return bottom;
                }
                int top = i + width * maxY;
                if (top != cellIndex && pipesComponent.GetPipeStatus(top) == status)
                {
                    yield return top;
                }
            }

            for (int j = minY; j < maxY; j++)
            {
                int left = minX + width * j;
                if (left != cellIndex && pipesComponent.GetPipeStatus(left) == status)
                {
                    yield return left;
                }
                int right = maxX + width * j;
                if (right != cellIndex && pipesComponent.GetPipeStatus(right) == status)
                {
                    yield return right;
                }
            }
        }

        // PORTED_RVA: 0x5d26f70
        public static PipeSourcesBitIndex GetWaterSourceSide(LocationDescription locationDescription, int pipeIndex, int sourceCellIndex)
        {
            int width = locationDescription.GridSizeX;
            int pipeY = pipeIndex / width;
            int srcY = sourceCellIndex / width;
            if (pipeY < srcY)
            {
                return PipeSourcesBitIndex.UpSide;
            }
            if (srcY < pipeY)
            {
                return PipeSourcesBitIndex.DownSide;
            }

            int pipeX = pipeIndex % width;
            int srcX = sourceCellIndex % width;
            if (pipeX < srcX)
            {
                return PipeSourcesBitIndex.RightSide;
            }
            if (pipeX > srcX)
            {
                return PipeSourcesBitIndex.LeftSide;
            }
            return PipeSourcesBitIndex.SelfSource;
        }
    }
}
