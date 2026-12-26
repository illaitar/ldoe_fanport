// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceableObject
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzSliceableObject : BzSliceableBase
    {
        // PORTED_RVA: 0x959e844
        protected override AdapterAndMesh GetAdapterAndMesh(Renderer renderer)
        {
            MeshRenderer meshRenderer = renderer as MeshRenderer;
            if (meshRenderer == null)
            {
                return null;
            }
            AdapterAndMesh result = new AdapterAndMesh();
            result.mesh = meshRenderer.gameObject.GetComponent<MeshFilter>().sharedMesh;
            result.adapter = new BzSliceMeshFilterAdapter(renderer.transform);
            return result;
        }

        // PORTED_RVA: 0x959e9c8
        public BzSliceableObject()
        {
        }
    }
}
