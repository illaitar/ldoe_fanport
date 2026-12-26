// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.BunkerSceneRoofChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using Core;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker
{
    public class BunkerSceneRoofChecker : ThreadedJob
    {
        private readonly BuilderCellCoords _startCoords;
        private readonly List<int> _wallsGrid;
        private readonly int _wallsGridSizeX;
        private readonly int _wallsGridSizeZ;
        private HashSet<int> _result;

        // PORTED_RVA: 0x4b84b48
        public BunkerSceneRoofChecker(Vector3 startPosition, List<int> wallsGrid, int wallsGridSizeX, int wallsGridSizeZ)
        {
            _wallsGrid = wallsGrid;
            _wallsGridSizeX = wallsGridSizeX;
            _wallsGridSizeZ = wallsGridSizeZ;
            _startCoords = PositionToCoords(startPosition);
        }

        // PORTED_RVA: 0x4b84e5c
        public HashSet<int> GetResult()
        {
            return _result;
        }

        // PORTED_RVA: 0x4b84e64
        protected override void ThreadFunction()
        {
            _result = FindRoof();
        }

        // PORTED_RVA: 0x4b84e84
        private HashSet<int> FindRoof()
        {
            Dictionary<int, BuilderCellCoords> dictionary = new Dictionary<int, BuilderCellCoords>();
            Dictionary<int, BuilderCellCoords> dictionary2 = new Dictionary<int, BuilderCellCoords>();
            dictionary2[Key(_startCoords)] = _startCoords;
            while (dictionary2.Count > 0)
            {
                BuilderCellCoords value = dictionary2.ElementAt(0).Value;
                int key = Key(value);
                dictionary2.Remove(key);
                dictionary[key] = value;
                foreach (BuilderCellCoords neighbor in GetNeighbors(value))
                {
                    int key2 = Key(neighbor);
                    if (!dictionary.ContainsKey(key2) && !dictionary2.ContainsKey(key2))
                    {
                        dictionary2[key2] = neighbor;
                    }
                }
            }
            HashSet<int> hashSet = new HashSet<int>();
            for (int i = 1; i < _wallsGridSizeZ; i += 2)
            {
                for (int j = 1; j < _wallsGridSizeX; j += 2)
                {
                    if (!dictionary.ContainsKey(Key(j, i)))
                    {
                        hashSet.Add(Key((j - 1) / 2, (i - 1) / 2));
                    }
                }
            }
            return hashSet;
        }

        // PORTED_RVA: 0x4b84c28
        private BuilderCellCoords PositionToCoords(Vector3 position)
        {
            int num = (int)((float)_wallsGridSizeX / 2f);
            int num2 = (int)((float)_wallsGridSizeZ / 2f);
            int x = Mathf.RoundToInt(position.x / 2f + (float)num / 2f - 0.5f) * 2 + 1;
            int z = Mathf.RoundToInt(position.z / 2f + (float)num2 / 2f - 0.5f) * 2 + 1;
            return new BuilderCellCoords(x, z);
        }

        // PORTED_RVA: 0x4b853ec
        private IEnumerable<BuilderCellCoords> GetNeighbors(BuilderCellCoords coords)
        {
            List<BuilderCellCoords> list = new List<BuilderCellCoords>();
            if (!GridContainsElement(coords.X + 1, coords.Z) && !CheckCellFrontier(coords.X + 1, coords.Z))
            {
                list.Add(new BuilderCellCoords(coords.X + 2, coords.Z));
            }
            if (!GridContainsElement(coords.X - 1, coords.Z) && !CheckCellFrontier(coords.X - 1, coords.Z))
            {
                list.Add(new BuilderCellCoords(coords.X - 2, coords.Z));
            }
            if (!GridContainsElement(coords.X, coords.Z + 1) && !CheckCellFrontier(coords.X, coords.Z + 1))
            {
                list.Add(new BuilderCellCoords(coords.X, coords.Z + 2));
            }
            if (!GridContainsElement(coords.X, coords.Z - 1) && !CheckCellFrontier(coords.X, coords.Z - 1))
            {
                list.Add(new BuilderCellCoords(coords.X, coords.Z - 2));
            }
            return list;
        }

        // PORTED_RVA: 0x4b857a4
        private bool GridContainsElement(int x, int z)
        {
            return _wallsGrid.Contains(Key(x, z));
        }

        // PORTED_RVA: 0x4b8580c
        private bool CheckCellFrontier(int x, int z)
        {
            return x <= 0 || z <= 0 || x >= _wallsGridSizeX - 1 || z >= _wallsGridSizeZ - 1;
        }

        // PORTED_RVA: 0x4b853dc
        private int Key(BuilderCellCoords cellCoords)
        {
            return cellCoords.X + _wallsGridSizeX * cellCoords.Z;
        }

        // PORTED_RVA: 0x4b85798
        private int Key(int x, int z)
        {
            return x + _wallsGridSizeX * z;
        }
    }
}
