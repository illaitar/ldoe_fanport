// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WallsPlaceFindingHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public static class WallsPlaceFindingHelper
    {
        private static readonly global::System.Collections.Generic.List<global::System.ValueTuple<int, int>> _acceptableShiftsForPathfinding;
        private static global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> _checkedShiftedCells;

        // PORTED_RVA: 0x4c519a8
        static WallsPlaceFindingHelper()
        {
            _acceptableShiftsForPathfinding = new global::System.Collections.Generic.List<global::System.ValueTuple<int, int>>
            {
                (2, 0),
                (1, 1),
                (1, -1),
                (-2, 0),
                (-1, 1),
                (-1, -1),
            };
            _checkedShiftedCells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords>();
        }

        // PORTED_RVA: 0x4c50798
        public static global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> FindNextPlace(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords startCell, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords prevStartCell, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords checkedCell, int buildDirection, global::System.Collections.Generic.ICollection<global::System.ValueTuple<int, int>> availableCoords, global::System.Collections.Generic.ICollection<global::System.ValueTuple<int, int>> bordersCoords)
        {
            if (availableCoords.Contains(CellToTuple(startCell)))
            {
                return startCell;
            }

            if (CellToTuple(prevStartCell) != CellToTuple(startCell))
            {
                return NearAvailableCell(startCell, availableCoords);
            }

            ResetStatics();
            foreach (var shift in _acceptableShiftsForPathfinding)
            {
                int shiftX = IsWallDirectionX(checkedCell) ? shift.Item1 * buildDirection : shift.Item2;
                int shiftZ = IsWallDirectionX(checkedCell) ? shift.Item2 : shift.Item1 * buildDirection;
                var shifted = CheckShiftedCoords(checkedCell, shiftX, shiftZ, availableCoords);
                if (shifted.HasValue)
                {
                    _checkedShiftedCells.Add(shifted.Value);
                }
            }

            if (_checkedShiftedCells.Count > 0)
            {
                foreach (var cell in _checkedShiftedCells)
                {
                    if (bordersCoords.Contains(CellToTuple(cell)))
                    {
                        return cell;
                    }
                }

                return _checkedShiftedCells[0];
            }

            return NearAvailableCell(checkedCell, availableCoords);
        }

        // PORTED_RVA: 0x4c513d8
        public static int CalcNewBuildDirection(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords oldCoords, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords newCoords, global::System.Collections.Generic.ICollection<global::System.ValueTuple<int, int>> availableCoords)
        {
            if (IsWallsNear(newCoords, oldCoords))
            {
                int diff = IsWallDirectionX(newCoords) ? newCoords.X - oldCoords.X : newCoords.Z - oldCoords.Z;
                return diff >= 0 ? 1 : -1;
            }

            return GetVacantDirection(newCoords, availableCoords);
        }

        // PORTED_RVA: 0x4c51278
        private static global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> CheckShiftedCoords(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cell, int shiftX, int shiftZ, global::System.Collections.Generic.ICollection<global::System.ValueTuple<int, int>> availableCoords)
        {
            var shifted = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(cell.X + shiftX, cell.Z + shiftZ);
            return availableCoords.Contains(CellToTuple(shifted)) ? (global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords>)shifted : null;
        }

        // PORTED_RVA: 0x4c50ec4
        private static global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> NearAvailableCell(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords start, global::System.Collections.Generic.IEnumerable<global::System.ValueTuple<int, int>> coords)
        {
            global::System.Nullable<global::Assets.Core.Game.Battle.Builder.BuilderCellCoords> nearest = null;
            float minDist = float.MaxValue;
            foreach (var coord in coords)
            {
                var cell = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(coord.Item1, coord.Item2);
                float dx = start.X - cell.X;
                float dz = start.Z - cell.Z;
                float dist = global::UnityEngine.Mathf.Sqrt(dx * dx + dz * dz);
                if (dist < minDist)
                {
                    nearest = cell;
                    minDist = dist;
                }
            }

            return nearest;
        }

        // PORTED_RVA: 0x4c51260
        private static bool IsWallDirectionX(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords start)
        {
            return (start.Z + 1) % 2 == 1;
        }

        // PORTED_RVA: 0x4c514a8
        private static bool IsWallsNear(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords wallCoords1, global::Assets.Core.Game.Battle.Builder.BuilderCellCoords wallCoords2)
        {
            if (IsWallDirectionX(wallCoords1))
            {
                float dz = wallCoords1.Z - wallCoords2.Z;
                float dzSq = dz * dz;
                float dx1 = (wallCoords1.X + 1) - wallCoords2.X;
                if (global::UnityEngine.Mathf.Sqrt(dx1 * dx1 + dzSq) <= 1f)
                {
                    return true;
                }

                float dx2 = (wallCoords1.X - 1) - wallCoords2.X;
                return global::UnityEngine.Mathf.Sqrt(dx2 * dx2 + dzSq) <= 1f;
            }
            else
            {
                float dx = wallCoords1.X - wallCoords2.X;
                float dxSq = dx * dx;
                float dz1 = (wallCoords1.Z + 1) - wallCoords2.Z;
                if (global::UnityEngine.Mathf.Sqrt(dxSq + dz1 * dz1) <= 1f)
                {
                    return true;
                }

                float dz2 = (wallCoords1.Z - 1) - wallCoords2.Z;
                return global::UnityEngine.Mathf.Sqrt(dxSq + dz2 * dz2) <= 1f;
            }
        }

        // PORTED_RVA: 0x4c516a4
        private static int GetVacantDirection(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords wallCoords, global::System.Collections.Generic.ICollection<global::System.ValueTuple<int, int>> availableCoords)
        {
            int positiveScore = 0;
            int negativeScore = 0;
            if (IsWallDirectionX(wallCoords))
            {
                if (CheckShiftedCoords(wallCoords, 2, 0, availableCoords).HasValue)
                {
                    positiveScore += 3;
                }

                if (CheckShiftedCoords(wallCoords, 1, 1, availableCoords).HasValue)
                {
                    positiveScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, 1, -1, availableCoords).HasValue)
                {
                    positiveScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, -2, 0, availableCoords).HasValue)
                {
                    negativeScore += 3;
                }

                if (CheckShiftedCoords(wallCoords, -1, 1, availableCoords).HasValue)
                {
                    negativeScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, -1, -1, availableCoords).HasValue)
                {
                    negativeScore += 1;
                }
            }
            else
            {
                if (CheckShiftedCoords(wallCoords, 0, 2, availableCoords).HasValue)
                {
                    positiveScore += 3;
                }

                if (CheckShiftedCoords(wallCoords, 1, 1, availableCoords).HasValue)
                {
                    positiveScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, -1, 1, availableCoords).HasValue)
                {
                    positiveScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, 0, -2, availableCoords).HasValue)
                {
                    negativeScore += 3;
                }

                if (CheckShiftedCoords(wallCoords, 1, -1, availableCoords).HasValue)
                {
                    negativeScore += 1;
                }

                if (CheckShiftedCoords(wallCoords, -1, -1, availableCoords).HasValue)
                {
                    negativeScore += 1;
                }
            }

            return positiveScore >= negativeScore ? 1 : -1;
        }

        // PORTED_RVA: 0x4c50e60
        private static global::System.ValueTuple<int, int> CellToTuple(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cell)
        {
            return (cell.X, cell.Z);
        }

        // PORTED_RVA: 0x4c51930
        private static void ResetStatics()
        {
            _checkedShiftedCells.Clear();
        }
    }
}
