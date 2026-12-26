// PORTED_CLASS: BzKovSoft.ObjectSlicer.Polygon.LoopIndex
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.Polygon
{
    internal class LoopIndex
    {
        public BzPolyLoop loop;
        public LoopNode<int> indexPointer;
        public Vector2 vector2d;

        // PORTED_RVA: 0x95a6c40
        public LoopIndex(BzPolyLoop loop, LoopNode<int> indexPointer, Vector2 vector2d)
        {
            this.loop = loop;
            this.indexPointer = indexPointer;
            this.vector2d = vector2d;
        }
    }
}
