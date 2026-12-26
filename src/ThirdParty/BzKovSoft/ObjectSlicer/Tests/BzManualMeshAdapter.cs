// PORTED_CLASS: BzKovSoft.ObjectSlicer.Tests.BzManualMeshAdapter
using System;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.Tests
{
    public class BzManualMeshAdapter : IBzSliceAdapter
    {
        // PORTED_RVA: 0x95abd70
        public Vector3 GetFixedPos(BzMeshData meshData, int index)
        {
            return meshData.Vertices[index];
        }

        // PORTED_RVA: 0x95abdcc
        public Vector3 GetWorldPos(BzMeshData meshData, int index)
        {
            return meshData.Vertices[index];
        }

        // PORTED_RVA: 0x95abe28
        public Vector3 InverseTransformDirection(Vector3 p)
        {
            return p;
        }

        // PORTED_RVA: 0x95abe2c
        public void RebuildMesh(Mesh mesh, Material[] materials, Renderer meshRenderer)
        {
            throw new NotSupportedException();
        }

        // PORTED_RVA: 0x95abe64
        public Vector3 GetObjectCenterInWorldSpace()
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x95abea8
        public BzManualMeshAdapter()
        {
        }
    }
}
