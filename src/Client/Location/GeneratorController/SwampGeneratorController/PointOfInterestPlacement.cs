// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PointOfInterestPlacement
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    public readonly struct PointOfInterestPlacement
    {
        public readonly string Id;
        public readonly Vector2 Position;
        public readonly float Rotation;

        // PORTED_RVA: 0x55922ec
        public PointOfInterestPlacement(string id, Vector2 position, float rotation)
        {
            Id = id;
            Position = position;
            Rotation = rotation;
        }
    }
}
