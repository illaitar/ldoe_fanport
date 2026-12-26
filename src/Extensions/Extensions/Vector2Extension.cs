// PORTED_CLASS: Extensions.Vector2Extension
using Models.Maths;
using UnityEngine;

namespace Extensions
{
    public static class Vector2Extension
    {
        // PORTED_RVA: 0x6097acc
        public static float Angle(this Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
            return direction.x < 0f ? angle + 360f : angle;
        }

        // PORTED_RVA: 0x6097b08
        public static float AngleXY(this Vector3 direction)
        {
            float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
            return direction.x < 0f ? angle + 360f : angle;
        }

        // PORTED_RVA: 0x6097b44
        public static float AngleXZ(this Vector3 direction)
        {
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            return direction.x < 0f ? angle + 360f : angle;
        }

        // PORTED_RVA: 0x6097b84
        public static Vector3 RotateVector(this Vector3 direction, float angle)
        {
            return Quaternion.Euler(0f, angle, 0f) * direction;
        }

        // PORTED_RVA: 0x6097bec
        public static Vector3 RotateVector(this Vector3 direction, Vector3 rotationVector)
        {
            return Quaternion.Euler(rotationVector) * direction;
        }

        // PORTED_RVA: 0x6097c64
        public static Vector3 RotationVector(this Vector3 direction)
        {
            return new Vector3(0f, direction.AngleXZ(), 0f);
        }

        // PORTED_RVA: 0x6097cac
        public static Vector2 ToVector2(this Vector2D vector2D)
        {
            return new Vector2(vector2D.x, vector2D.y);
        }

        // PORTED_RVA: 0x6097cb0
        public static Vector3 ToVector3(this Vector2D vector2D)
        {
            return new Vector3(vector2D.x, 0f, vector2D.y);
        }

        // PORTED_RVA: 0x6097cbc
        public static Vector2D ToVector2D(this Vector2 vector2)
        {
            return new Vector2D(vector2.x, vector2.y);
        }

        // PORTED_RVA: 0x6097cd8
        public static Vector2D ToVector2D(this Vector3 vector3)
        {
            return new Vector2D(vector3.x, vector3.z);
        }

        // PORTED_RVA: 0x6097cf8
        public static float[] ToArray(this Vector3 vector)
        {
            return new float[] { vector.x, vector.y, vector.z };
        }
    }
}
