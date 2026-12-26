// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.RotationLimits
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public struct RotationLimits
    {
        public Vector2 XRotation;
        public Vector2 YRotation;
        public static RotationLimits Default;

        // PORTED_RVA: 0x4db1b68
        static RotationLimits()
        {
            Default = new RotationLimits
            {
                XRotation = new Vector2(-70f, 70f),
                YRotation = new Vector2(0f, 360f),
            };
        }
    }
}
