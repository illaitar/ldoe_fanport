// PORTED_CLASS: Client.Game.Battle.Location.Roads.TracesDrawer.TracesDrawerDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads.TracesDrawer
{
    public class TracesDrawerDescription
    {
        // PORTED_RVA: 0x525c50c
        public string ClearMaterialShader { get; }

        // PORTED_RVA: 0x525c514
        public string PaintMaterialShader { get; }

        // PORTED_RVA: 0x525c51c
        public string RecoveryMaterialShader { get; }

        // PORTED_RVA: 0x525c524
        public string StartTexture { get; }

        // PORTED_RVA: 0x525c52c
        public byte HideTrailsChannelsMask { get; }

        // PORTED_RVA: 0x525c534
        public byte DrawChannelsWhiteList { get; }

        // PORTED_RVA: 0x525c53c
        public List<string> TraceTextures { get; }

        // PORTED_RVA: 0x525c544
        public Dictionary<string, string> CustomTraceTextures { get; }

        // PORTED_RVA: 0x525c54c
        public bool NeedDecrease { get; }

        // PORTED_RVA: 0x525c554
        public Vector2Int DecreasedSize { get; }

        // PORTED_RVA: 0x525c55c
        public CoverageDensityMode CoverageDensityMode { get; }

        // PORTED_RVA: 0x52553c4
        public TracesDrawerDescription(IDictionary<string, object> descrNode)
        {
            ClearMaterialShader = descrNode.GetString("clear_material_shader", "shader_RoadSystemClear");
            PaintMaterialShader = descrNode.GetString("paint_material_shader", "shader_RoadSystemPaint");
            RecoveryMaterialShader = descrNode.GetString("recovery_material_shader", "shader_RoadSystemRecovery");
            StartTexture = descrNode.GetString("start_texture", "");
            HideTrailsChannelsMask = (byte)RoadsHelper.ConvertStringToChannelMask(descrNode.GetString("hide_trails_channels_mask", ""));
            DrawChannelsWhiteList = (byte)RoadsHelper.ConvertStringToChannelMask(descrNode.GetString("draw_channels_white_list", ""));
            TraceTextures = descrNode.GetStringList("trace_textures", Consts.DefaultTraceTextures);
            CustomTraceTextures = descrNode.TryGetDictionary("custom_trace_textures");
            NeedDecrease = descrNode.GetBool("need_decrease", false);
            DecreasedSize = descrNode.GetVector2Int("decreased_size", default(Vector2Int));
            CoverageDensityMode = RoadsHelper.ConvertStringToCoverageDensityMode(descrNode.GetString("coverage_density_mode", ""));
        }
    }
}
