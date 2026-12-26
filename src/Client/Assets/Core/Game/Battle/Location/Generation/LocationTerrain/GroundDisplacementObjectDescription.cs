// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class GroundDisplacementObjectDescription
    {
        // PORTED_RVA: 0x4b20500
        public global::UnityEngine.Vector3 Position { get; }
        // PORTED_RVA: 0x4b2050c
        public float Radius { get; }
        // PORTED_RVA: 0x4b20514
        public float Strength { get; }

        // PORTED_RVA: 0x4b2051c
        public GroundDisplacementObjectDescription(float radius, float strength, global::UnityEngine.Vector3 position)
        {
            Radius = radius;
            Strength = strength;
            Position = position;
        }

        // PORTED_RVA: 0x4b2056c
        public GroundDisplacementObjectDescription(global::System.Collections.Generic.IDictionary<string, object> node, global::UnityEngine.Vector3 position)
        {
            Position = position;
            Radius = node.GetFloat("radius");
            Strength = node.GetFloat("strength");
        }

        // PORTED_RVA: 0x4b2062c
        public float GetDisplaceCoeff(global::UnityEngine.Vector3 vertexPosition)
        {
            float distance = Vector3.Distance(vertexPosition, Position);
            return 1f / (Mathf.Exp(Strength * (distance / Radius - Radius)) + 1f);
        }
    }
}
