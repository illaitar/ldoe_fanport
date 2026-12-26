// PORTED_CLASS: Assets.Core.Models.Location.GroundMaterialSettings
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class GroundMaterialSettings
    {
        // PORTED_RVA: 0x5cf27e8
        public string GroundMaterial { get; }

        // PORTED_RVA: 0x5cf27f0
        public bool GenerateGroundMaterial { get; }

        // PORTED_RVA: 0x5cf27f8
        public string GroundShader { get; }

        // PORTED_RVA: 0x5cf2800
        public IEnumerable<string> GroundShaderKeyWords { get; }

        // PORTED_RVA: 0x5cf2808
        public string Layer0TexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2810
        public Vector2 Layer0Scale { get; }

        // PORTED_RVA: 0x5cf2818
        public string Layer1TexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2820
        public Vector2 Layer1Scale { get; }

        // PORTED_RVA: 0x5cf2828
        public string Layer2TexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2830
        public Vector2 Layer2Scale { get; }

        // PORTED_RVA: 0x5cf2838
        public string LayerWetTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2840
        public Vector2 LayerWetScale { get; }

        // PORTED_RVA: 0x5cf2848
        public string LayerMixTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2850
        public Vector2 LayerMixScale { get; }

        // PORTED_RVA: 0x5cf2858
        public bool UseCoverageSystemLayers { get; }

        // PORTED_RVA: 0x5cf2860
        public string GreenChannelCoverageTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2868
        public Vector2 GreenChannelCoverageScale { get; }

        // PORTED_RVA: 0x5cf2870
        public string BlueChannelCoverageTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2878
        public Vector2 BlueChannelCoverageScale { get; }

        // PORTED_RVA: 0x5cf2880
        public string AlphaChannelCoverageTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2888
        public Vector2 AlphaChannelCoverageScale { get; }

        // PORTED_RVA: 0x5cf2890
        public GroundMaterialSettings(IDictionary<string, object> descrNode)
        {
            GroundMaterial = descrNode.GetString("ground_material", string.Empty);
            GenerateGroundMaterial = descrNode.GetBool("generate_ground_material", false);
            GroundShader = descrNode.GetString("ground_shader", "shader_Terrain");
            GroundShaderKeyWords = descrNode.GetStringList("ground_shader_keywords");
            Layer0TexPathAddressable = descrNode.GetString("layer_0_tex_path_addressable", string.Empty);
            Layer0Scale = descrNode.GetVector2("layer_0_scale", default(Vector2));
            Layer1TexPathAddressable = descrNode.GetString("layer_1_tex_path_addressable", string.Empty);
            Layer1Scale = descrNode.GetVector2("layer_1_scale", default(Vector2));
            Layer2TexPathAddressable = descrNode.GetString("layer_2_tex_path_addressable", string.Empty);
            Layer2Scale = descrNode.GetVector2("layer_2_scale", default(Vector2));
            LayerWetTexPathAddressable = descrNode.GetString("layer_wet_tex_path_addressable", string.Empty);
            LayerWetScale = descrNode.GetVector2("layer_wet_scale", default(Vector2));
            LayerMixTexPathAddressable = descrNode.GetString("layer_mix_tex_path_addressable", string.Empty);
            LayerMixScale = descrNode.GetVector2("layer_mix_scale", default(Vector2));
            UseCoverageSystemLayers = descrNode.GetBool("use_coverage_system_layers", false);
            GreenChannelCoverageTexPathAddressable = descrNode.GetString("green_channel_coverage_tex_path_addressable", string.Empty);
            GreenChannelCoverageScale = descrNode.GetVector2("green_channel_coverage_scale", default(Vector2));
            BlueChannelCoverageTexPathAddressable = descrNode.GetString("blue_channel_coverage_tex_path_addressable", string.Empty);
            BlueChannelCoverageScale = descrNode.GetVector2("blue_channel_coverage_scale", default(Vector2));
            AlphaChannelCoverageTexPathAddressable = descrNode.GetString("alpha_channel_coverage_tex_path_addressable", string.Empty);
            AlphaChannelCoverageScale = descrNode.GetVector2("alpha_channel_coverage_scale", default(Vector2));
        }
    }
}
