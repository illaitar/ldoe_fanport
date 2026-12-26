// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.PackingRectangle
using System;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public struct PackingRectangle : IEquatable<PackingRectangle>, IComparable<PackingRectangle>
    {
        public int Id;
        public uint SortKey;
        public uint X;
        public uint Y;
        public uint Width;
        public uint Height;

        // PORTED_RVA: 0x8c50968
        public uint Right => X + Width;

        // PORTED_RVA: 0x8c50978
        public uint Bottom => Y + Height;

        // PORTED_RVA: 0x8c50500
        public uint Area => Width * Height;

        // PORTED_RVA: 0x8c5051c
        public uint Perimeter => (Width + Height) * 2u;

        // PORTED_RVA: 0x8c50558
        public uint BiggerSide => Math.Max(Width, Height);

        // PORTED_RVA: 0x8c505e8
        public uint PathologicalMultiplier
        {
            get
            {
                uint ratioW = Height != 0u ? Width / Height : 0u;
                uint ratioH = Width != 0u ? Height / Width : 0u;
                return Width * Height * (Width > Height ? ratioW : ratioH);
            }
        }

        // PORTED_RVA: 0x8c4fbc0
        public PackingRectangle(uint x, uint y, uint width, uint height, int id = -1)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Id = id;
            SortKey = 0u;
        }

        // PORTED_RVA: 0x8c50988
        public override string ToString()
        {
            return "{ X=" + X + ", Y=" + Y + ", Width=" + (Width + ", Height=") + Height + ", Id=" + Id + " }";
        }

        // PORTED_RVA: 0x8c50bec
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Width, Height, Id);
        }

        // PORTED_RVA: 0x8c50c84
        public bool Equals(PackingRectangle other)
        {
            return X == other.X && Y == other.Y && Width == other.Width && Height == other.Height && Id == other.Id;
        }

        // PORTED_RVA: 0x8c50ce0
        public override bool Equals(object obj)
        {
            return obj is PackingRectangle other && Equals(other);
        }

        // PORTED_RVA: 0x8c50d98
        public int CompareTo(PackingRectangle other)
        {
            return -SortKey.CompareTo(other.SortKey);
        }
    }
}
