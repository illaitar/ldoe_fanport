// PORTED_CLASS: Client.Game.Battle.Location.Roads.SurfaceRoadsDescription
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Extensions;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class SurfaceRoadsDescription : RoadsDescriptionBase
    {
        // PORTED_RVA: 0x5257cc0
        public int CountGridElementsInLinePerChunk { get; }

        // PORTED_RVA: 0x5257cc8
        public int DefaultSurfaceCode { get; }

        // PORTED_RVA: 0x5257cd0
        public int SurfaceHeightLevelOffset { get; }

        // PORTED_RVA: 0x5257cd8
        public IDictionary<byte, string> SurfaceCodeToId { get; }

        // PORTED_RVA: 0x5257ce0
        public List<float> AlphaValueToSurfaceCodeBorders { get; }

        // PORTED_RVA: 0x5257ce8
        public SurfaceRoadsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            CountGridElementsInLinePerChunk = descrNode.GetInt("count_grid_elements_in_line_per_chunk", 0);
            DefaultSurfaceCode = descrNode.GetInt("default_surface_code", 0);
            SurfaceHeightLevelOffset = descrNode.GetInt("surface_height_level_offset", 0);
            SurfaceCodeToId = descrNode.GetDictionaryByteString("surface_code_to_id");
            AlphaValueToSurfaceCodeBorders = descrNode.GetFloatList("alpha_value_to_surface_code_borders");
        }

        // PORTED_RVA: 0x5257e38
        public override IRoadsController CreateRoadsController(GameManager manager, LocationDescription description, Camera camera, Transform locationTransform)
        {
            return new SurfaceRoadsController(this, description);
        }
    }
}
