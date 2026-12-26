// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceMeshFilterAdapter
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzSliceMeshFilterAdapter : IBzSliceAdapter
    {
        private Matrix4x4 _l2w;
        private Matrix4x4 _w2l;

        // PORTED_RVA: 0x95991d0
        public BzSliceMeshFilterAdapter(Transform transform)
        {
            _l2w = transform.localToWorldMatrix;
            _w2l = transform.worldToLocalMatrix;
        }

        // PORTED_RVA: 0x9599244
        public Vector3 GetFixedPos(BzMeshData meshData, int index)
        {
            return meshData.Vertices[index];
        }

        // PORTED_RVA: 0x95992a0
        public Vector3 GetWorldPos(BzMeshData meshData, int index)
        {
            return _l2w.MultiplyPoint3x4(meshData.Vertices[index]);
        }

        // PORTED_RVA: 0x9599360
        public Vector3 InverseTransformDirection(Vector3 p)
        {
            Vector3 vector = _l2w.MultiplyPoint3x4(Vector3.zero);
            return _w2l.MultiplyPoint3x4(p + vector);
        }

        // PORTED_RVA: 0x959947c
        public void RebuildMesh(Mesh mesh, Material[] materials, Renderer meshRenderer)
        {
            meshRenderer.gameObject.GetComponent<MeshFilter>().mesh = mesh;
            meshRenderer.sharedMaterials = materials;
        }

        // PORTED_RVA: 0x9599508
        public Vector3 GetObjectCenterInWorldSpace()
        {
            return _l2w.MultiplyPoint3x4(Vector3.zero);
        }
    }
}
