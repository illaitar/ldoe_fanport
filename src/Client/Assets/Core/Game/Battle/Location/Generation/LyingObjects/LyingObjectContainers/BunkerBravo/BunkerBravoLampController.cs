// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo.BunkerBravoLampController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo
{
    public class BunkerBravoLampController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer
    {
        public global::UnityEngine.Gradient LightColorGradient;
        public global::UnityEngine.Material LampMaterial;

        // PORTED_RVA: 0x4b0396c
        public void InitLocationLimitedResource(double value, double max)
        {
            UpdateLightColor((float)(value / max));
        }

        // PORTED_RVA: 0x4b039ec
        public void UpdateLocationLimitedResource(double oldValue, double newValue, double max)
        {
            UpdateLightColor((float)(newValue / max));
        }

        // PORTED_RVA: 0x4b03978
        private void UpdateLightColor(float value)
        {
            LampMaterial.SetColor("_TintColor", LightColorGradient.Evaluate(value));
        }

        // PORTED_RVA: 0x4b039f8
        public BunkerBravoLampController()
        {
        }
    }
}
