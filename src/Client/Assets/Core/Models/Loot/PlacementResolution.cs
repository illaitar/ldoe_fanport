// PORTED_CLASS: Assets.Core.Models.Loot.PlacementResolution
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Loot
{
    public readonly struct PlacementResolution
    {
        public readonly IFurnitureBuildingDescription View;
        public readonly PlacementIssue Issue;
        public readonly string Detail;

        // PORTED_RVA: 0x5cd8a80
        public bool IsResolved => Issue == PlacementIssue.None;

        // PORTED_RVA: 0x5cd8a48
        public PlacementResolution(IFurnitureBuildingDescription view, PlacementIssue issue, string detail = default)
        {
            View = view;
            Issue = issue;
            Detail = detail;
        }
    }
}
