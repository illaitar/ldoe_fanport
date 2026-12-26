// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData
namespace Assets.Core.Game.Battle.Location.SunLight
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "FixedSunLightSystemData.asset", menuName = "FixedSunLightSystemData", order = 9998)]
    public sealed class FixedSunLightSystemData : global::UnityEngine.ScriptableObject
    {
        [global::UnityEngine.HeaderAttribute("Main")]
        [global::UnityEngine.SerializeField]
        private bool enablePointLight;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color cameraBackgroundColor = global::UnityEngine.Color.black;
        [global::UnityEngine.HeaderAttribute("Fog")]
        [global::UnityEngine.SerializeField]
        private bool fogEnabled;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector2 fogDistance = new global::UnityEngine.Vector2(25f, 35f);
        [global::UnityEngine.SerializeField]
        private bool isManualFogColor;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color fogColor = global::UnityEngine.Color.white;
        [global::UnityEngine.HeaderAttribute("Sun")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color sunLightColor = global::UnityEngine.Color.white;
        [global::UnityEngine.SerializeField]
        private float sunLightIntensity = 1f;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 sunLightRotation = new global::UnityEngine.Vector3(90f, 90f, 0f);
        [global::UnityEngine.HeaderAttribute("Environment")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color skyColor = global::UnityEngine.Color.white;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color equatorColor = global::UnityEngine.Color.white;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Color groundColor = global::UnityEngine.Color.white;
        [global::UnityEngine.HeaderAttribute("Shadows")]
        [global::UnityEngine.SerializeField]
        private float shadowStrength = 0.92f;
        [global::UnityEngine.SerializeField]
        private bool isShadowsAcneFaded;
        // PORTED_RVA: 0x4b8e088
        public static global::UnityEngine.Color FixedSkyColor = new global::UnityEngine.Color(0.5f, 0.5f, 0.5f, 1f);
        public static global::UnityEngine.Color FixedEquatorColor = new global::UnityEngine.Color(0.5f, 0.5f, 0.5f, 1f);
        public static global::UnityEngine.Color FixedGroundColor = new global::UnityEngine.Color(0.5f, 0.5f, 0.5f, 1f);

        public bool EnablePointLight
        {
            // PORTED_RVA: 0x4b8dfac
            get => enablePointLight;
        }

        public global::UnityEngine.Color CameraBackgroundColor
        {
            // PORTED_RVA: 0x4b8dfb4
            get => cameraBackgroundColor;
        }

        public bool FogEnabled
        {
            // PORTED_RVA: 0x4b8dfc0
            get => fogEnabled;
        }

        public global::UnityEngine.Vector2 FogDistance
        {
            // PORTED_RVA: 0x4b8dfc8
            get => fogDistance;
        }

        public bool IsManualFogColor
        {
            // PORTED_RVA: 0x4b8dfd0
            get => isManualFogColor;
        }

        public global::UnityEngine.Color FogColor
        {
            // PORTED_RVA: 0x4b8dfd8
            get => fogColor;
        }

        public global::UnityEngine.Color SunLightColor
        {
            // PORTED_RVA: 0x4b8dfe4
            get => sunLightColor;
        }

        public float SunLightIntensity
        {
            // PORTED_RVA: 0x4b8dff0
            get => sunLightIntensity;
        }

        public global::UnityEngine.Vector3 SunLightRotation
        {
            // PORTED_RVA: 0x4b8dff8
            get => sunLightRotation;
        }

        public global::UnityEngine.Color SkyColor
        {
            // PORTED_RVA: 0x4b8e004
            get => skyColor;
        }

        public global::UnityEngine.Color EquatorColor
        {
            // PORTED_RVA: 0x4b8e010
            get => equatorColor;
        }

        public global::UnityEngine.Color GroundColor
        {
            // PORTED_RVA: 0x4b8e01c
            get => groundColor;
        }

        public float ShadowStrength
        {
            // PORTED_RVA: 0x4b8e028
            get => shadowStrength;
        }

        public bool IsShadowAcneFaded
        {
            // PORTED_RVA: 0x4b8e030
            get => isShadowsAcneFaded;
        }

        // PORTED_RVA: 0x4b8e038
        public FixedSunLightSystemData()
        {
        }
    }
}
