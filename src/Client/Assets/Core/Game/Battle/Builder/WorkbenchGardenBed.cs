// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchGardenBed
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    [Serializable]
    public sealed class WorkbenchGardenBed
    {
        public Transform Transform;
        public float Length;

        // PORTED_RVA: 0x4c77a3c
        public Vector3 GetPosition(float lenghtShift, float freeSpace)
        {
            float random = UnityEngine.Random.Range(-freeSpace * 0.5f, freeSpace * 0.5f);
            return Vector3.Lerp(PointFrom(), PointTo(), (random + lenghtShift) / Length);
        }

        // PORTED_RVA: 0x4c77adc
        private Vector3 PointFrom()
        {
            return Transform.rotation * (Transform.position + Vector3.back * Length * 0.5f);
        }

        // PORTED_RVA: 0x4c77bcc
        private Vector3 PointTo()
        {
            return Transform.rotation * (Transform.position + Vector3.forward * Length * 0.5f);
        }

        // PORTED_RVA: 0x4c77cbc
        public void DrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(PointFrom(), PointTo());
        }

        // PORTED_RVA: 0x4c77d2c
        public WorkbenchGardenBed()
        {
        }
    }
}
