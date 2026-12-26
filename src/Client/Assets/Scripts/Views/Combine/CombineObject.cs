// PORTED_CLASS: Assets.Scripts.Views.Combine.CombineObject
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Scripts.Views.Combine
{
    [Serializable]
    public class CombineObject
    {
        [SerializeField]
        private MeshFilter _meshFilter;

        [SerializeField]
        private MeshRenderer _meshRenderer;

        [SerializeField]
        private Material _material;

        [SerializeField]
        private bool _useShadow;

        public MeshFilter MeshFilter
        {
            // PORTED_RVA: 0x53cf6cc
            get => _meshFilter;
        }

        public MeshRenderer MeshRenderer
        {
            // PORTED_RVA: 0x53cf6d4
            get => _meshRenderer;
        }

        public Material Material
        {
            // PORTED_RVA: 0x53cf6dc
            get => _material;
        }

        public bool UseShadow
        {
            // PORTED_RVA: 0x53cf6e4
            get => _useShadow;
        }

        // PORTED_RVA: 0x53cf6ec
        public CombineObject()
        {
        }
    }
}
