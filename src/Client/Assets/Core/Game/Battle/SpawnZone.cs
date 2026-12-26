// PORTED_CLASS: Assets.Core.Game.Battle.SpawnZone
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Core.Game.Battle
{
    public class SpawnZone
    {
        private readonly List<Vector3> _spawnPoints;
        private int _currentIndex;

        // PORTED_RVA: 0x4a49d60
        public int SpawnPointsCount => _spawnPoints.Count;

        // PORTED_RVA: 0x4a49da8
        public SpawnZone(List<Vector3> spawnPoints)
        {
            _spawnPoints = spawnPoints;
            _currentIndex = 0;
        }

        // PORTED_RVA: 0x4a49de0
        public bool TryGetNextSpawnPoint(out Vector3 spawnPoint)
        {
            if (_currentIndex < _spawnPoints.Count)
            {
                spawnPoint = _spawnPoints[_currentIndex];
                _currentIndex++;
                return true;
            }

            spawnPoint = Vector3.zero;
            return false;
        }

        // PORTED_RVA: 0x4a49ec0
        public static List<Vector3> Rent()
        {
            return CollectionPool<List<Vector3>, Vector3>.Get();
        }

        // PORTED_RVA: 0x4a49f24
        public void Release()
        {
            CollectionPool<List<Vector3>, Vector3>.Release(_spawnPoints);
        }
    }
}
