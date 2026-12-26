// PORTED_CLASS: BzKovSoft.ObjectSlicer.IndexVector
using System;

namespace BzKovSoft.ObjectSlicer
{
    public struct IndexVector : IEquatable<IndexVector>
    {
        public readonly int From;
        public readonly int To;

        // PORTED_RVA: 0x9598b7c
        public IndexVector(int from, int to)
        {
            From = from;
            To = to;
        }

        // PORTED_RVA: 0x9598b84
        public bool Equals(IndexVector obj)
        {
            if (From == obj.From)
            {
                return To == obj.To;
            }
            return false;
        }

        // PORTED_RVA: 0x9598b9c
        public override string ToString()
        {
            return "(" + From + " -> " + To + ")";
        }
    }
}
