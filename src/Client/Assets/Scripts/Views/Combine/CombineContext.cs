// PORTED_CLASS: Assets.Scripts.Views.Combine.CombineContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Sync.Views.Combine;
using UnityEngine;

namespace Assets.Scripts.Views.Combine
{
    public class CombineContext : ICombineContext
    {
        private readonly Vector3 _position;
        private readonly MeshFilter _meshFilter;
        private readonly MeshRenderer _renderer;
        private readonly Material _material;
        private readonly bool _useShadow;

        public Vector3 Position
        {
            // PORTED_RVA: 0x53cf644
            get => _position;
        }

        public Mesh Mesh
        {
            // PORTED_RVA: 0x53cf650
            get => _meshFilter.sharedMesh;
        }

        public MeshRenderer Renderer
        {
            // PORTED_RVA: 0x53cf668
            get => _renderer;
        }

        public Material Material
        {
            // PORTED_RVA: 0x53cf670
            get => _material;
        }

        public bool UseShadow
        {
            // PORTED_RVA: 0x53cf678
            get => _useShadow;
        }

        public Matrix4x4 Matrix
        {
            // PORTED_RVA: 0x53cf680
            get => _meshFilter.transform.localToWorldMatrix;
        }

        // PORTED_RVA: 0x53cf5b4
        public CombineContext(Vector3 position, MeshFilter meshFilter, MeshRenderer renderer, Material material, bool useShadow)
        {
            _position = position;
            _meshFilter = meshFilter;
            _renderer = renderer;
            _material = material;
            _useShadow = useShadow;
        }
    }
}
