// PORTED_CLASS: BzKovSoft.ObjectSlicer.OneObjectItemMesh
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class OneObjectItemMesh
    {
        // PORTED_RVA: 0x95a0d4c
        // PORTED_RVA: 0x95a0d54
        public bool Side { get; set; }

        // PORTED_RVA: 0x95a0d5c
        // PORTED_RVA: 0x95a0d64
        public SliceType SliceType { get; set; }

        // PORTED_RVA: 0x95a0d6c
        // PORTED_RVA: 0x95a0d74
        public Renderer MeshRenderer { get; set; }

        // PORTED_RVA: 0x95a0d7c
        // PORTED_RVA: 0x95a0d84
        public BzMeshDataDissector MeshDissector { get; set; }

        // PORTED_RVA: 0x95a0d8c
        // PORTED_RVA: 0x95a0d94
        public BzMeshData MeshData { get; set; }

        // PORTED_RVA: 0x95a0d9c
        // PORTED_RVA: 0x95a0da4
        public BzMeshItemData Mesh { get; set; }

        // PORTED_RVA: 0x95a0dac
        // PORTED_RVA: 0x95a0db4
        public float Volume { get; set; }

        // PORTED_RVA: 0x95a0dbc
        // PORTED_RVA: 0x95a0dc8
        public Vector3 CenterOfMass { get; set; }

        // PORTED_RVA: 0x95a0dd4
        // PORTED_RVA: 0x95a0de0
        public Vector3 CenterOfPoints { get; set; }

        // PORTED_RVA: 0x959b7f8
        public void AddMesh(OneObjectItemMesh another)
        {
            Volume += another.Volume;
            float num = another.Volume / (Volume + another.Volume);
            float num2 = another.Mesh.triangles.Count / (Mesh.triangles.Count + another.Mesh.triangles.Count);
            CenterOfMass += CenterOfMass * (1f - num) + another.CenterOfMass * num;
            CenterOfPoints += CenterOfPoints * (1f - num2) + another.CenterOfPoints * num2;
            Mesh.triangles.AddRange(another.Mesh.triangles);
        }

        // PORTED_RVA: 0x9599eac
        public OneObjectItemMesh()
        {
        }
    }
}
