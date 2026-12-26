// PORTED_CLASS: Assets.Core.Game.Battle.CameraSystem.CameraParams
namespace Assets.Core.Game.Battle.CameraSystem
{
    [global::System.Serializable]
    public sealed class CameraParams
    {
        public float FieldOfView = 15f;
        public float CameraHeight = 0.75f;
        public float AngleX = 55f;
        public float AngleY = 55f;
        public float DefaultDistance = 50f;
        public float FogDistance;
        public float ZoomSpeedModifier = 15f;
        public bool RegularInterpolate = true;
        public float MaximumCameraDistance = 80f;
        public float MinimumCameraDistance = 20f;
        public global::UnityEngine.Vector3 CameraOffsetPosition;
        public global::UnityEngine.Vector3 AudioListenerLocalPositionOffset;
        public global::UnityEngine.Vector3 AudioListenerLocalRotationOffset;
        public global::Assets.Core.Manager.ModelViews.ClampInfo MinZoomClamp;
        public global::Assets.Core.Manager.ModelViews.ClampInfo MaxZoomClamp;

        // PORTED_RVA: 0x4bec6f8
        // PORTED_RVA: 0x4bec700
        public bool IsOffsetRelativeToCharacter { get; private set; }

        // PORTED_RVA: 0x4bec708
        public CameraParams()
        {
        }

        // PORTED_RVA: 0x4bec740
        public CameraParams(global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription description)
        {
            SetParams(description);
        }

        // PORTED_RVA: 0x4bec79c
        public void SetParams(global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription description)
        {
            FieldOfView = description.FieldOfView;
            CameraHeight = description.CameraHeight;
            AngleX = description.AngleX;
            AngleY = description.AngleY;
            DefaultDistance = description.DefaultDistance;
            FogDistance = description.FogDistance;
            ZoomSpeedModifier = description.ZoomSpeedModifier;
            RegularInterpolate = description.RegularInterpolate;
            MaximumCameraDistance = description.MaxCameraDistance;
            MinimumCameraDistance = description.MinCameraDistance;
            CameraOffsetPosition = description.CameraOffsetPosition;
            IsOffsetRelativeToCharacter = description.IsOffsetRelativeToCharacter;
            AudioListenerLocalPositionOffset = description.AudioListenerLocalPositionOffset;
            AudioListenerLocalRotationOffset = description.AudioListenerLocalRotationOffset;
            MinZoomClamp = description.MinZoomClamp;
            MaxZoomClamp = description.MaxZoomClamp;
        }
    }
}
