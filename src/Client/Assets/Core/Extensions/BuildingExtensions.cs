// PORTED_CLASS: Assets.Core.Extensions.BuildingExtensions
namespace Assets.Core.Extensions
{
    public static class BuildingExtensions
    {
        // PORTED_RVA: 0x5b5c1cc
        public static bool IsConsumer(this global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            return building.BuildingCommunications.IsConsumer;
        }

        // PORTED_RVA: 0x5b5c2e4
        public static bool IsProducer(this global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            return building.BuildingCommunications.IsProducer;
        }

        // PORTED_RVA: 0x5b5c3fc
        public static bool IsCommunicationBuilding(this global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            return building.IsProducer() || building.IsConsumer();
        }
    }
}
