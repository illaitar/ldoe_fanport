// PORTED_CLASS: Models.BuilderWalls.BuilderWalls
using System;
using System.Collections.Generic;
using Models.BuilderWallsRules;

namespace Models.BuilderWalls
{
    public class BuilderWalls : IBuilderWalls
    {
        private readonly IBuilderWallsRules _wallsRules;
        private readonly IDictionary<int, byte> _wallsSettings;
        private readonly IDictionary<int, int> _occupiedWalls = new Dictionary<int, int>();
        private readonly IDictionary<int, IEnumerable<int>> _idToWallIndexesCache = new Dictionary<int, IEnumerable<int>>();

        // PORTED_RVA: 0x8c4989c
        public BuilderWalls(IBuilderWallsRules wallsRules, IDictionary<int, byte> wallsSettings)
        {
            if (wallsRules == null)
            {
                throw new ArgumentException("wrong wallsRules argument");
            }
            _wallsRules = wallsRules;
            if (wallsSettings == null)
            {
                throw new ArgumentException("wrong wallsSettings argument");
            }
            _wallsSettings = wallsSettings;
        }

        // PORTED_RVA: 0x8c49a28
        public IEnumerable<int> CalculateWallsIndexes(int x, int y, int sizeX, int sizeY, int localWallIndex)
        {
            return _wallsRules.GetWallsIndexes(x, y, sizeX, sizeY, localWallIndex);
        }

        // PORTED_RVA: 0x8c49b04
        public bool ContainsWall(int wallIndex)
        {
            return _wallsSettings.ContainsKey(wallIndex);
        }

        // PORTED_RVA: 0x8c49bb0
        public bool IsWallAvailable(int wallIndex)
        {
            return _wallsSettings.TryGetValue(wallIndex, out byte settings) && CheckWallSetting(settings, 0);
        }

        // PORTED_RVA: 0x8c49c88
        public bool IsWallVisible(int wallIndex)
        {
            return _wallsSettings.TryGetValue(wallIndex, out byte settings) && CheckWallSetting(settings, 1);
        }

        // PORTED_RVA: 0x8c49d54
        public bool IsWallFree(int wallIndex, int ignoreId)
        {
            return !_occupiedWalls.TryGetValue(wallIndex, out int id) || id == ignoreId;
        }

        // PORTED_RVA: 0x8c49e2c
        public void Occupy(int id, IEnumerable<int> wallsIndexes)
        {
            List<int> list = new List<int>();
            _idToWallIndexesCache.Add(id, list);
            foreach (int wallIndex in wallsIndexes)
            {
                _occupiedWalls.Add(wallIndex, id);
                list.Add(wallIndex);
            }
        }

        // PORTED_RVA: 0x8c4a2a8
        public void Free(int id)
        {
            IEnumerable<int> wallIndexes = _idToWallIndexesCache[id];
            _idToWallIndexesCache.Remove(id);
            foreach (int wallIndex in wallIndexes)
            {
                _occupiedWalls.Remove(wallIndex);
            }
        }

        // PORTED_RVA: 0x8c49c7c
        private bool CheckWallSetting(int wallSettings, int settingIndex)
        {
            return ((wallSettings >> settingIndex) & 1) != 0;
        }
    }
}
