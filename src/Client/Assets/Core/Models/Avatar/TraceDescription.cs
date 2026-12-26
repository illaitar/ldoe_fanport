// PORTED_CLASS: Assets.Core.Models.Avatar.TraceDescription
using System;
using System.Collections.Generic;
using Client.Game.Battle.Location.Roads;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar
{
    public class TraceDescription : Description.Description
    {
        // PORTED_RVA: 0x5f3c738
        public int IntId { get; }

        // PORTED_RVA: 0x5f3c740
        public float Duration { get; }

        // PORTED_RVA: 0x5f3c748
        public bool IsDestructible { get; }

        // PORTED_RVA: 0x5f3c750
        public bool NeedOverrideBrushScale { get; }

        // PORTED_RVA: 0x5f3c758
        public Vector2 OverrideBrushScale { get; }

        // PORTED_RVA: 0x5f3c760
        public bool NeedOverrideBrushStrength { get; }

        // PORTED_RVA: 0x5f3c768
        public Vector2 OverrideBrushStrength { get; }

        // PORTED_RVA: 0x5f3c770
        public string TextureTraceId { get; }

        // PORTED_RVA: 0x5f3c778
        public int TextureTraceIntId { get; }

        // PORTED_RVA: 0x5f3c780
        public bool IsCustomTextureTrace { get; }

        // PORTED_RVA: 0x5f3c788
        public byte ColorChannel { get; }

        // PORTED_RVA: 0x5f3c790
        public TraceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IntId = HashCode.Combine(Id);
            Duration = descrNode.GetFloat("duration", 0f);
            IsDestructible = descrNode.GetBool("is_destructible", true);
            NeedOverrideBrushScale = descrNode.ContainsKey("override_brush_scale");
            OverrideBrushScale = descrNode.GetVector2("override_brush_scale", default);
            NeedOverrideBrushStrength = descrNode.ContainsKey("override_brush_strength");
            OverrideBrushStrength = descrNode.GetVector2("override_brush_strength", default);
            TextureTraceId = descrNode.GetString("texture_trace_id", string.Empty);
            TextureTraceIntId = string.IsNullOrEmpty(TextureTraceId) ? 0 : HashCode.Combine(TextureTraceId);
            IsCustomTextureTrace = !string.IsNullOrEmpty(TextureTraceId);
            ColorChannel = RoadsHelper.ConvertStringToByteMask(descrNode.GetString("color_channel", string.Empty));
        }

        // PORTED_RVA: 0x5f3cad0
        public Vector2 GetBrushScale(Vector2 brushScale)
        {
            return NeedOverrideBrushScale ? OverrideBrushScale : brushScale;
        }

        // PORTED_RVA: 0x5f3cae0
        public Vector2 GetBrushStrength(Vector2 brushStrength)
        {
            return NeedOverrideBrushStrength ? OverrideBrushStrength : brushStrength;
        }
    }
}
