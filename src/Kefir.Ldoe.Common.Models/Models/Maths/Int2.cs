// PORTED_CLASS: Models.Maths.Int2
namespace Models.Maths
{
    public struct Int2
    {
        // PORTED_RVA: 0x8b2b04c
        public static readonly Int2 Zero = new Int2(0, 0);
        public static readonly Int2 One = new Int2(1, 1);
        public static readonly Int2 Up = new Int2(0, 1);
        public static readonly Int2 Down = new Int2(0, -1);
        public static readonly Int2 Left = new Int2(-1, 0);
        public static readonly Int2 Right = new Int2(1, 0);

        public int x;
        public int y;

        // PORTED_RVA: 0x8b2ae78
        public Int2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        // PORTED_RVA: 0x8b2ae80
        public static bool operator ==(Int2 a, Int2 b)
        {
            return a.x == b.x && a.y == b.y;
        }

        public static bool operator !=(Int2 a, Int2 b)
        {
            return !(a == b);
        }

        // PORTED_RVA: 0x8b2ae8c
        public override string ToString()
        {
            return string.Format("({0}, {1})", x, y);
        }

        // PORTED_RVA: 0x8b2af20
        public bool Equals(Int2 other)
        {
            return x.Equals(other.x) && y == other.y;
        }

        // PORTED_RVA: 0x8b2af64
        public override bool Equals(object obj)
        {
            if (obj is Int2 other)
            {
                return Equals(other);
            }
            return false;
        }

        // PORTED_RVA: 0x8b2b010
        public override int GetHashCode()
        {
            return (x.GetHashCode() * 397) ^ y.GetHashCode();
        }
    }
}
