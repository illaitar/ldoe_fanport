// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzMeshSliceResult
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzMeshSliceResult
    {
        public SliceType sliceType;
        public BzSliceEdgeResult[] sliceEdges;
        public Renderer renderer;

        // PORTED_RVA: 0x95995bc
        public BzMeshSliceResult()
        {
        }
    }
}
