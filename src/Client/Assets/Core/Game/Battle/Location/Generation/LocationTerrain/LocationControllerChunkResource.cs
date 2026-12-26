// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkResource
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerChunkResource : global::System.IDisposable
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk _chunk;
        private readonly string _resourceType;
        private readonly string _layerName;
        private global::UnityEngine.GameObject _object;
        private global::UnityEngine.Transform _transform;
        private global::UnityEngine.MeshRenderer _meshRenderer;
        private global::UnityEngine.Mesh _mesh;
        private bool _inited;

        // PORTED_RVA: 0x4b29498
        public LocationControllerChunkResource(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, string resourceType, string layerName = "")
        {
            _chunk = chunk;
            _resourceType = resourceType;
            _layerName = layerName;
        }

        // PORTED_RVA: 0x4b2995c
        private void LazyInit()
        {
            if (_inited)
            {
                return;
            }
            _inited = true;
            string layer = string.IsNullOrEmpty(_layerName) ? "ShadowCasterDynamic" : _layerName;
            _object = ProceduralHelper.CreateEmptyGameObject(null, _resourceType, layer, false, false);
            _transform = _object.transform;
            _transform.SetParent(_chunk.ChunkTransform, false);
            _meshRenderer = _object.GetComponent<MeshRenderer>();
        }

        // PORTED_RVA: 0x4b29a78
        public void Attach(global::UnityEngine.GameObject gameObject)
        {
            LazyInit();
            gameObject.transform.SetParent(_transform);
        }

        // PORTED_RVA: 0x4b29ab8
        public void SetMaterial(global::UnityEngine.Material material)
        {
            if (!_inited)
            {
                return;
            }
            if (_meshRenderer.sharedMaterial == null)
            {
                _meshRenderer.sharedMaterial = material;
                _chunk.ReflectionController?.RegisterReflectionRenderer(_meshRenderer);
            }
        }

        // PORTED_RVA: 0x4b294f8
        public void SetVisible(bool state)
        {
            if (_meshRenderer != null && _meshRenderer.enabled != state)
            {
                _meshRenderer.enabled = state;
            }
        }

        // PORTED_RVA: 0x4b29b7c
        public void Combine()
        {
            if (!_inited)
            {
                return;
            }
            _mesh = ProceduralHelper.CombineMesh(_object, false);
            _meshRenderer.enabled = true;
            _chunk.ReflectionController?.RegisterReflectionRenderer(_meshRenderer);
        }

        // PORTED_RVA: 0x4b29728
        public void Dispose()
        {
            if (_inited)
            {
                _chunk.ReflectionController?.UnregisterReflectionObjects(_object);
                Object.Destroy(_mesh);
                _mesh = null;
                Object.Destroy(_object);
                _object = null;
                _inited = false;
            }
        }
    }
}
