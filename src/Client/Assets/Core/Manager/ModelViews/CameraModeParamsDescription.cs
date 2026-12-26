// PORTED_CLASS: Assets.Core.Manager.ModelViews.CameraModeParamsDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public sealed class CameraModeParamsDescription
    {
        // PORTED_RVA: 0x5837cbc
        public float MaxCameraDistance { get; }

        // PORTED_RVA: 0x5837cc4
        public float MinCameraDistance { get; }

        // PORTED_RVA: 0x5837ccc
        public float ZoomSpeedModifier { get; }

        // PORTED_RVA: 0x5837cd4
        public bool RegularInterpolate { get; }

        // PORTED_RVA: 0x5837cdc
        public float FieldOfView { get; }

        // PORTED_RVA: 0x5837ce4
        public float AngleX { get; }

        // PORTED_RVA: 0x5837cec
        public float AngleY { get; }

        // PORTED_RVA: 0x5837cf4
        public float CameraHeight { get; }

        // PORTED_RVA: 0x5837cfc
        public Vector3 CameraOffsetPosition { get; }

        // PORTED_RVA: 0x5837d08
        public bool IsOffsetRelativeToCharacter { get; }

        // PORTED_RVA: 0x5837d10
        public Vector3 AudioListenerLocalPositionOffset { get; }

        // PORTED_RVA: 0x5837d1c
        public Vector3 AudioListenerLocalRotationOffset { get; }

        // PORTED_RVA: 0x5837d28
        public float DefaultDistance { get; }

        // PORTED_RVA: 0x5837d30
        public float FogDistance { get; }

        // PORTED_RVA: 0x5837d38
        public ClampInfo MinZoomClamp { get; }

        // PORTED_RVA: 0x5837d44
        public ClampInfo MaxZoomClamp { get; }

        // PORTED_RVA: 0x5837d50
        public CameraModeParamsDescription(IDictionary<string, object> node)
        {
            MaxCameraDistance = node.GetFloat("max_camera_distance");
            MinCameraDistance = node.GetFloat("min_camera_distance");
            ZoomSpeedModifier = node.GetFloat("zoom_speed_modifier");
            RegularInterpolate = node.GetBool("regular_interpolation");
            FieldOfView = node.GetFloat("field_of_view");
            AngleX = node.GetFloat("angle_x");
            AngleY = node.GetFloat("angle_y");
            CameraHeight = node.GetFloat("camera_height");
            CameraOffsetPosition = node.GetVector3("camera_offset_position", Vector3.zero);
            IsOffsetRelativeToCharacter = node.GetBool("is_offset_relative_to_character");
            AudioListenerLocalPositionOffset = node.GetVector3("audio_listener_local_position_offset", Vector3.zero);
            AudioListenerLocalRotationOffset = node.GetVector3("audio_listener_local_rotation_offset", Vector3.zero);
            DefaultDistance = node.GetFloat("default_camera_distance");
            FogDistance = node.GetFloat("camera_fog_distance");
            MinZoomClamp = GetClamp(node, "min_zoom_camera_movement_clamp");
            MaxZoomClamp = GetClamp(node, "max_zoom_camera_movement_clamp");
        }

        // PORTED_RVA: 0x58380fc
        private static ClampInfo GetClamp(IDictionary<string, object> node, string s)
        {
            var dict = node.GetDictionaryStringFloat(s);
            var xMin = dict.TryGetValue("x_clamp_min", out var xMinVal) ? xMinVal : 0f;
            var xMax = dict.TryGetValue("x_clamp_max", out var xMaxVal) ? xMaxVal : 0f;
            var yMin = dict.TryGetValue("y_clamp_min", out var yMinVal) ? yMinVal : 0f;
            var yMax = dict.TryGetValue("y_clamp_max", out var yMaxVal) ? yMaxVal : 0f;
            return new ClampInfo(xMin, xMax, yMin, yMax);
        }
    }
}
