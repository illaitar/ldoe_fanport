// PORTED_CLASS: Assets.Core.Models.Characters.RotationClamp
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Models.Characters
{
    public struct RotationClamp
    {
        private bool Enable;
        private Vector3 MinRotation;
        private Vector3 MaxRotation;

        // PORTED_RVA: 0x5e4c530
        private RotationClamp(bool enable, Vector3 minRotation, Vector3 maxRotation)
        {
            Enable = enable;
            MinRotation = minRotation;
            MaxRotation = maxRotation;
        }

        // PORTED_RVA: 0x5e3e2a8
        public static RotationClamp CreateEmpty()
        {
            return new RotationClamp(false, Vector3.zero, Vector3.zero);
        }

        // PORTED_RVA: 0x5e4c544
        public static RotationClamp Create(Vector3 minRotation, Vector3 maxRotation)
        {
            return new RotationClamp(true, minRotation, maxRotation);
        }

        // PORTED_RVA: 0x5e44330
        public Vector3 Clamp(Vector3 rotation)
        {
            if (!Enable)
            {
                return rotation;
            }

            Vector3 converted = ConvertVector(rotation);
            Vector3 clamped = new Vector3(
                Mathf.Clamp(converted.x, MinRotation.x, MaxRotation.x),
                Mathf.Clamp(converted.y, MinRotation.y, MaxRotation.y),
                Mathf.Clamp(converted.z, MinRotation.z, MaxRotation.z));
            return (rotation - converted) + clamped;
        }

        // PORTED_RVA: 0x5e4c564
        private Vector3 ConvertVector(Vector3 rotation)
        {
            return new Vector3(
                rotation.x > 180f ? 360f - rotation.x : rotation.x,
                rotation.y > 180f ? 360f - rotation.y : rotation.y,
                rotation.z > 180f ? 360f - rotation.z : rotation.z);
        }
    }
}
