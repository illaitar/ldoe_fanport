// PORTED_CLASS: Assets.Core.Models.Location.LocationStreamingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationStreamingDescription
    {
        // PORTED_RVA: 0x5d08b00
        public float ViewDistance { get; }
        // PORTED_RVA: 0x5d08b08
        public float MinimapRadius { get; }
        // PORTED_RVA: 0x5d08b10
        public float EnterMargin { get; }
        // PORTED_RVA: 0x5d08b18
        public int MaterializeCellsPerFrame { get; }
        // PORTED_RVA: 0x5d08b20
        public int ReleaseCellsPerFrame { get; }

        // PORTED_RVA: 0x5d08b28
        public LocationStreamingDescription(IDictionary<string, object> node)
        {
            ViewDistance = node.GetFloat("view_distance", 32f);
            MinimapRadius = node.GetFloat("minimap_radius", 30f);
            EnterMargin = node.GetFloat("enter_margin", 4f);
            MaterializeCellsPerFrame = node.GetInt("materialize_cells_per_frame", 4);
            ReleaseCellsPerFrame = node.GetInt("release_cells_per_frame", 8);
        }
    }
}
