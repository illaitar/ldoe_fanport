// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceColliderAdapter
using System;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    internal class BzSliceColliderAdapter : IBzSliceAdapter
    {
        private Matrix4x4 _l2w;
        private Matrix4x4 _w2l;

        // PORTED_RVA: 0x9598cec
        public BzSliceColliderAdapter(Transform transform)
        {
            _l2w = transform.localToWorldMatrix;
            _w2l = transform.worldToLocalMatrix;
        }

        // PORTED_RVA: 0x9598d60
        public Vector3 GetFixedPos(BzMeshData meshData, int index)
        {
            return meshData.Vertices[index];
        }

        // PORTED_RVA: 0x9598dbc
        public Vector3 GetWorldPos(BzMeshData meshData, int index)
        {
            return _l2w.MultiplyPoint3x4(meshData.Vertices[index]);
        }

        // PORTED_RVA: 0x9598e7c
        public Vector3 InverseTransformDirection(Vector3 p)
        {
            Vector3 vector = _l2w.MultiplyPoint3x4(Vector3.zero);
            return _w2l.MultiplyPoint3x4(p + vector);
        }

        // PORTED_RVA: 0x9598f98
        public void RebuildMesh(Mesh mesh, Material[] materials, Renderer meshRenderer)
        {
            throw new NotSupportedException();
        }

        // PORTED_RVA: 0x9598fd0
        public Vector3 GetObjectCenterInWorldSpace()
        {
            return _l2w.MultiplyPoint3x4(Vector3.zero);
        }
    }
}
