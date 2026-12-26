// PORTED_CLASS: Assets.Core.Models.Location.SpawnZoneDescription
using System;
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class SpawnZoneDescription
    {
        // PORTED_RVA: 0x5d13a0c
        public Vector3 Center { get; }
        // PORTED_RVA: 0x5d13a18
        public float Radius { get; }
        // PORTED_RVA: 0x5d13a20
        public float GridStep { get; }

        // PORTED_RVA: 0x5d13a28
        public SpawnZoneDescription(IDictionary<string, object> descrNode)
        {
            Center = descrNode.GetVector3("center", Vector3.zero);
            Radius = descrNode.GetFloat("radius", 0f);
            GridStep = descrNode.GetFloat("grid_step", 0f);
        }

        // PORTED_RVA: 0x5d13b04
        public Vector3 GetRandomPositionInZone(System.Random random)
        {
            float angle = (float)random.NextDouble() * (MathF.PI * 2f);
            float radius = Radius * Mathf.Sqrt((float)random.NextDouble());
            return new Vector3(Center.x + Mathf.Cos(angle) * radius, Center.y, Center.z + Mathf.Sin(angle) * radius);
        }
    }
}
