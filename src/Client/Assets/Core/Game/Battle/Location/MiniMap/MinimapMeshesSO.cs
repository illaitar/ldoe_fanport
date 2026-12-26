// PORTED_CLASS: Assets.Core.Game.Battle.Location.MiniMap.MinimapMeshesSO
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.MiniMap
{
    [CreateAssetMenu(fileName = "MinimapMeshesSO", menuName = "Minimap/Create New Meshes Config", order = 9998)]
    public sealed class MinimapMeshesSO : ScriptableObject, ISerializationCallbackReceiver
    {
        [Serializable]
        private class MinimapIcon
        {
            [SerializeField]
            public string Id;
            [SerializeField]
            public Mesh Mesh;

            // PORTED_RVA: 0x4ac9574
            public MinimapIcon()
            {
            }
        }

        [SerializeField]
        private List<MinimapIcon> _meshes;
        private IDictionary<string, Mesh> _meshesDict = new Dictionary<string, Mesh>();

        // PORTED_RVA: 0x4ac916c
        public Mesh GetMesh(string meshId)
        {
            if (_meshesDict.Count == 0)
            {
                CreateCache();
            }
            if (!_meshesDict.TryGetValue(meshId, out Mesh value))
            {
                return null;
            }
            return value;
        }

        // PORTED_RVA: 0x4ac94e4
        public void OnAfterDeserialize()
        {
            CreateCache();
        }

        // PORTED_RVA: 0x4ac92b8
        private void CreateCache()
        {
            _meshesDict = new Dictionary<string, Mesh>(_meshes.Count);
            foreach (MinimapIcon mesh in _meshes)
            {
                _meshesDict[mesh.Id] = mesh.Mesh;
            }
        }

        // PORTED_RVA: 0x4ac94e8
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4ac94ec
        public MinimapMeshesSO()
        {
        }
    }
}
