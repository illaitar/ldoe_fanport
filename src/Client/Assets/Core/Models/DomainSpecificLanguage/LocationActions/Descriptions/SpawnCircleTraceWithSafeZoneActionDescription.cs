// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SpawnCircleTraceWithSafeZoneActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Client.Game.Battle.Location.Roads;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SpawnCircleTraceWithSafeZoneActionDescription : LocationActionDescriptionBase
    {
        public IPointOfInterest Center
        {
            // PORTED_RVA: 0x45e3bbc
            get;
        }

        public string TraceId
        {
            // PORTED_RVA: 0x45e3bc4
            get;
        }

        public int TraceIntId
        {
            // PORTED_RVA: 0x45e3bcc
            get;
        }

        public string TextureTraceId
        {
            // PORTED_RVA: 0x45e3bd4
            get;
        }

        public int TextureTraceIntId
        {
            // PORTED_RVA: 0x45e3bdc
            get;
        }

        public bool IsCustomTextureTrace
        {
            // PORTED_RVA: 0x45e3be4
            get;
        }

        public string SafeZoneTextureTraceId
        {
            // PORTED_RVA: 0x45e3bec
            get;
        }

        public int SafeZoneTextureTraceIntId
        {
            // PORTED_RVA: 0x45e3bf4
            get;
        }

        public bool IsCustomSafeZoneTextureTrace
        {
            // PORTED_RVA: 0x45e3bfc
            get;
        }

        public IAmount StartRadius
        {
            // PORTED_RVA: 0x45e3c04
            get;
        }

        public IAmount MaxRadius
        {
            // PORTED_RVA: 0x45e3c0c
            get;
        }

        public IAmount GrowTime
        {
            // PORTED_RVA: 0x45e3c14
            get;
        }

        public float BrushStrength
        {
            // PORTED_RVA: 0x45e3c1c
            get;
        }

        public IPointOfInterest SafeZoneCenter
        {
            // PORTED_RVA: 0x45e3c24
            get;
        }

        public IAmount SafeZoneRadius
        {
            // PORTED_RVA: 0x45e3c2c
            get;
        }

        public byte SafeZoneChannelMask
        {
            // PORTED_RVA: 0x45e3c34
            get;
        }

        // PORTED_RVA: 0x45e3c3c
        public SpawnCircleTraceWithSafeZoneActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Center = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("center"));
            SafeZoneCenter = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("safe_zone_center"));
            TraceId = descrNode.GetString("trace_id");
            TraceIntId = HashCode.Combine(TraceId);
            TextureTraceId = descrNode.GetString("texture_trace_id");
            TextureTraceIntId = string.IsNullOrEmpty(TextureTraceId) ? 0 : HashCode.Combine(TextureTraceId);
            IsCustomTextureTrace = !string.IsNullOrEmpty(TextureTraceId);
            SafeZoneTextureTraceId = descrNode.GetString("safe_zone_texture_trace_id");
            SafeZoneTextureTraceIntId = string.IsNullOrEmpty(SafeZoneTextureTraceId) ? 0 : HashCode.Combine(SafeZoneTextureTraceId);
            IsCustomSafeZoneTextureTrace = !string.IsNullOrEmpty(SafeZoneTextureTraceId);
            StartRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("start_radius", 0));
            MaxRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("max_radius", 0));
            SafeZoneRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("safe_zone_radius", 0));
            GrowTime = BuildTypedDescription<IAmount>(descrNode.GetValue("grow_time", 0));
            BrushStrength = descrNode.GetFloat("brush_strength");
            SafeZoneChannelMask = RoadsHelper.ConvertStringToByteMask(descrNode.GetString("safe_zone_channel_mask"));
        }
    }
}
