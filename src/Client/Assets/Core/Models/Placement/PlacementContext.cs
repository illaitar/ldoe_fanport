// PORTED_CLASS: Assets.Core.Models.Placement.PlacementContext
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.Placement
{
    public readonly struct PlacementContext
    {
        public readonly IPlacementGrid Grid;
        public readonly LocationModel Location;
        public readonly IClientReferences References;
        public readonly string GroupId;

        // PORTED_RVA: 0x5cab22c
        public PlacementContext(IPlacementGrid grid, LocationModel location, IClientReferences references, string groupId)
        {
            Grid = grid;
            Location = location;
            References = references;
            GroupId = groupId;
        }
    }
}
