// PORTED_CLASS: Assets.Core.Models.Location.DisplaceObjectConfig
namespace Assets.Core.Models.Location
{
    public readonly struct DisplaceObjectConfig
    {
        // PORTED_RVA: 0x5cfbc04
        public float Radius { get; }

        // PORTED_RVA: 0x5cfbc0c
        public float Strength { get; }

        // PORTED_RVA: 0x5cf9f18
        public DisplaceObjectConfig(float radius, float strength)
        {
            Radius = radius;
            Strength = strength;
        }
    }
}
