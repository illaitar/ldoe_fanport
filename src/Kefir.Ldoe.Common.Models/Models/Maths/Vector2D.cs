// PORTED_CLASS: Models.Maths.Vector2D
using System;
using System.Globalization;

namespace Models.Maths
{
    public struct Vector2D
    {
        // PORTED_RVA: 0x8b2bec0
        public static readonly Vector2D Zero = new Vector2D(0f, 0f);
        public static readonly Vector2D One = new Vector2D(1f, 1f);
        public static readonly Vector2D Up = new Vector2D(0f, 1f);
        public static readonly Vector2D Down = new Vector2D(0f, -1f);
        public static readonly Vector2D Left = new Vector2D(-1f, 0f);
        public static readonly Vector2D Right = new Vector2D(1f, 0f);

        public float x;
        public float y;

        // PORTED_RVA: 0x8b2b1f0
        public float SqrMagnitude => x * x + y * y;

        // PORTED_RVA: 0x8b2b69c
        public float Magnitude => (float)Math.Sqrt(SqrMagnitude);

        // PORTED_RVA: 0x8b2b528
        public Vector2D Normalized
        {
            get
            {
                float magnitude = Magnitude;
                if (Math.Abs(magnitude) > 0f)
                {
                    return this / magnitude;
                }
                return Zero;
            }
        }

        // PORTED_RVA: 0x8b2b2c0
        public Vector2D(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        // PORTED_RVA: 0x8b2b728
        public static float SqrDistance(Vector2D a, Vector2D b)
        {
            return (b - a).SqrMagnitude;
        }

        // PORTED_RVA: 0x8b2b7a8
        public static float Distance(Vector2D a, Vector2D b)
        {
            return (b - a).Magnitude;
        }

        // PORTED_RVA: 0x8b2b82c
        public static Vector2D Rotation(Vector2D v, float angle)
        {
            return RotationRad(v, angle * (float)Math.PI / 180f);
        }

        // PORTED_RVA: 0x8b2b8b4
        public static Vector2D RotationRad(Vector2D v, float rad)
        {
            float cos = (float)Math.Cos(rad);
            float sin = (float)Math.Sin(rad);
            return new Vector2D(v.x * cos + v.y * sin, v.y * cos - v.x * sin);
        }

        // PORTED_RVA: 0x8b2b958
        public static float Angle(Vector2D a, Vector2D b)
        {
            return AngleRad(a, b) * 180f / (float)Math.PI;
        }

        // PORTED_RVA: 0x8b2b9f0
        public static float AngleRad(Vector2D a, Vector2D b)
        {
            return (float)Math.Atan2(Cross(b, a), Dot(a, b));
        }

        // PORTED_RVA: 0x8b2baa8
        public static float DirectionAngle(Vector2D direction)
        {
            return Angle(Up, direction);
        }

        // PORTED_RVA: 0x8b2bb18
        public static Vector2D AngleToDirection(float angle)
        {
            return Rotation(Up, angle);
        }

        // PORTED_RVA: 0x8b2b610
        public static Vector2D Rotation90Clockwise(Vector2D v)
        {
            return new Vector2D(v.y, -v.x);
        }

        // PORTED_RVA: 0x8b2b450
        public static float Cross(Vector2D a, Vector2D b)
        {
            return a.x * b.y - a.y * b.x;
        }

        // PORTED_RVA: 0x8b2b1e0
        public static float Dot(Vector2D a, Vector2D b)
        {
            return a.x * b.x + a.y * b.y;
        }

        // PORTED_RVA: 0x8b2bb80
        public static Vector2D Lerp(Vector2D a, Vector2D b, float t)
        {
            t = t < 0f ? 0f : (t > 1f ? 1f : t);
            return new Vector2D(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        // PORTED_RVA: 0x8b2bbbc
        public static bool operator ==(Vector2D a, Vector2D b)
        {
            return Math.Abs(a.x - b.x) == 0f && Math.Abs(a.y - b.y) == 0f;
        }

        public static bool operator !=(Vector2D a, Vector2D b)
        {
            return !(a == b);
        }

        // PORTED_RVA: 0x8b2bc58
        public static Vector2D operator -(Vector2D a)
        {
            return new Vector2D(-a.x, -a.y);
        }

        // PORTED_RVA: 0x8b2ae3c
        public static Vector2D operator +(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.x + b.x, a.y + b.y);
        }

        // PORTED_RVA: 0x8b2ae24
        public static Vector2D operator -(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.x - b.x, a.y - b.y);
        }

        // PORTED_RVA: 0x8b2bc64
        public static Vector2D operator *(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.x * b.x, a.y * b.y);
        }

        // PORTED_RVA: 0x8b2bc70
        public static Vector2D operator +(Vector2D a, float value)
        {
            return new Vector2D(a.x + value, a.y + value);
        }

        // PORTED_RVA: 0x8b2bc7c
        public static Vector2D operator -(Vector2D a, float value)
        {
            return new Vector2D(a.x - value, a.y - value);
        }

        // PORTED_RVA: 0x8b2b460
        public static Vector2D operator *(Vector2D a, float value)
        {
            return new Vector2D(a.x * value, a.y * value);
        }

        // PORTED_RVA: 0x8b2ae30
        public static Vector2D operator /(Vector2D a, float value)
        {
            return new Vector2D(a.x / value, a.y / value);
        }

        // PORTED_RVA: 0x8b2bc88
        public override string ToString()
        {
            return string.Format("({0}, {1})", Convert.ToString(x, CultureInfo.InvariantCulture), Convert.ToString(y, CultureInfo.InvariantCulture));
        }

        // PORTED_RVA: 0x8b2bd6c
        public bool Equals(Vector2D other)
        {
            return x.Equals(other.x) && y.Equals(other.y);
        }

        // PORTED_RVA: 0x8b2bdb0
        public override bool Equals(object obj)
        {
            if (obj is Vector2D other)
            {
                return Equals(other);
            }
            return false;
        }

        // PORTED_RVA: 0x8b2be5c
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
