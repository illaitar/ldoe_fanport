#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public struct DRect
    {
        public double x;
        public double y;
        public double width;
        public double height;

        // PORTED_RVA: 0x8d18f10
        public Vector2 min
        {
            get => new Vector2((float)x, (float)y);
        }

        // PORTED_RVA: 0x8d18f20
        public Vector2 size
        {
            get => new Vector2((float)width, (float)height);
        }

        // PORTED_RVA: 0x8d18f30
        public DVector2 center
        {
            get => new DVector2(x + width * 0.5, y + height * 0.5);
        }

        // PORTED_RVA: 0x8d18e1c
        public DRect(Rect r)
        {
            x = r.x;
            y = r.y;
            width = r.width;
            height = r.height;
        }

        // PORTED_RVA: 0x8d18ea4
        public DRect(Vector2 o, Vector2 s)
        {
            x = o.x;
            y = o.y;
            width = s.x;
            height = s.y;
        }

        // PORTED_RVA: 0x8d18ec0
        public DRect(DRect r)
        {
            x = r.x;
            y = r.y;
            width = r.width;
            height = r.height;
        }

        // PORTED_RVA: 0x8d18ecc
        public DRect(float xx, float yy, float w, float h)
        {
            x = xx;
            y = yy;
            width = w;
            height = h;
        }

        // PORTED_RVA: 0x8d18ee8
        public DRect(double xx, double yy, double w, double h)
        {
            x = xx;
            y = yy;
            width = w;
            height = h;
        }

        // PORTED_RVA: 0x8d18ef4
        public Rect GetRect()
        {
            return new Rect((float)x, (float)y, (float)width, (float)height);
        }

        // PORTED_RVA: 0x8d18f48
        public override bool Equals(object obj)
        {
            DRect other = (DRect)obj;
            return other.x == x && other.y == y && other.width == width && other.height == height;
        }

        // PORTED_RVA: 0x8d19004
        public static bool operator ==(DRect a, DRect b)
        {
            return a.Equals(b);
        }

        // PORTED_RVA: 0x8d19094
        public static bool operator !=(DRect a, DRect b)
        {
            return !a.Equals(b);
        }

        // PORTED_RVA: 0x8d19128
        public override string ToString()
        {
            return string.Format("(x={0},y={1},w={2},h={3})", x.ToString("F5"), y.ToString("F5"), width.ToString("F5"), height.ToString("F5"));
        }

        // PORTED_RVA: 0x8d192e8
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ y.GetHashCode() ^ width.GetHashCode() ^ height.GetHashCode();
        }
    }
}
