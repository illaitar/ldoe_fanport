// PORTED_CLASS: Assets.Core.Game.Battle.Location.CoverageSystem.CoverageSystem
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.CoverageSystem
{
    [ExecuteAlways]
    [CreateAssetMenu(fileName = "CoverageSystemData.asset", menuName = "ScriptableObjects/CoverageSystemData", order = 9999)]
    public class CoverageSystem : ScriptableObject
    {
        [Header("Coverage Textures")]
        [SerializeField]
        private Texture2D mainTexture;
        [SerializeField]
        private Texture2D detailsTexture;
        [Header("Colorizing coverage textures red channels")]
        [SerializeField]
        private Color mainTextureDarkColor = new Color(0.565f, 0.544f, 0.8f, 1f);
        [SerializeField]
        private Color mainTextureLightColor = new Color(0.773f, 0.858f, 0.91f, 1f);
        [SerializeField]
        private Color detailsTextureDarkColor = new Color(0.73f, 0.823f, 0.88f, 1f);
        [SerializeField]
        private Color detailsTextureLightColor = new Color(0.73f, 0.823f, 0.88f, 1f);
        [Header("Effects parameters")]
        [SerializeField]
        private Color specularColor = new Color(0.32f, 0.36f, 0.4f, 1f);
        [SerializeField]
        private Color fresnelColor = new Color(0.743f, 0.941f, 0.99f, 1f);
        [SerializeField]
        private float snowflakesPower = 0.6f;
        [SerializeField]
        private float snowflakesSpeed = 1f;
        [Header("Textures transforms")]
        [SerializeField]
        private Vector2 snowScale = Vector2.one;
        [SerializeField]
        private Vector2 snowOffset = new Vector2(1.41f, 0f);
        [SerializeField]
        private Vector2 detailsScale = new Vector2(0.35f, 0.44f);
        [SerializeField]
        private Vector2 detailsOffset = Vector2.zero;

        private int? _mainTextureID;
        private int? _detailsTextureID;
        private int? _mainTextureDarkColorID;
        private int? _mainTextureLightColorID;
        private int? _detailsTextureDarkColorID;
        private int? _detailsTextureLightColorID;
        private int? _specularColorID;
        private int? _fresnelColorID;
        private int? _snowflakesPowerID;
        private int? _snowflakesSpeedID;
        private int? _mainTextureScaleID;
        private int? _detailsTextureScaleID;

        // PORTED_RVA: 0x4b75e04
        private int MainTextureID => (_mainTextureID ??= Shader.PropertyToID("_GESnowMainTexture"));

        // PORTED_RVA: 0x4b75eb0
        private int DetailsTextureID => (_detailsTextureID ??= Shader.PropertyToID("_GESnowDetailsTexture"));

        // PORTED_RVA: 0x4b75f5c
        private int MainTextureDarkColorID => (_mainTextureDarkColorID ??= Shader.PropertyToID("_GESnowTextureMainDarkColor"));

        // PORTED_RVA: 0x4b76008
        private int MainTextureLightColorID => (_mainTextureLightColorID ??= Shader.PropertyToID("_GESnowTextureMainLightColor"));

        // PORTED_RVA: 0x4b760b4
        private int DetailsTextureDarkColorID => (_detailsTextureDarkColorID ??= Shader.PropertyToID("_GESnowTextureDetailsLightColor"));

        // PORTED_RVA: 0x4b76160
        private int DetailsTextureLightColorID => (_detailsTextureLightColorID ??= Shader.PropertyToID("_GESnowTextureDetailsDarkColor"));

        // PORTED_RVA: 0x4b7620c
        private int SpecularColorID => (_specularColorID ??= Shader.PropertyToID("_GESnowSpecularColor"));

        // PORTED_RVA: 0x4b762b8
        private int FresnelColorID => (_fresnelColorID ??= Shader.PropertyToID("_GESnowFresnelColor"));

        // PORTED_RVA: 0x4b76364
        private int SnowflakesPowerID => (_snowflakesPowerID ??= Shader.PropertyToID("_GESnowflakesPower"));

        // PORTED_RVA: 0x4b76410
        private int SnowflakesSpeedID => (_snowflakesSpeedID ??= Shader.PropertyToID("_GESnowflakesSpeed"));

        // PORTED_RVA: 0x4b764bc
        private int MainTextureScaleID => (_mainTextureScaleID ??= Shader.PropertyToID("_GESnowMainTextureTransform"));

        // PORTED_RVA: 0x4b76568
        private int DetailsTextureScaleID => (_detailsTextureScaleID ??= Shader.PropertyToID("_GESnowDetailsTextureTransform"));

        // PORTED_RVA: 0x4b76614
        public void Apply()
        {
            UpdateShaderData();
        }

        // PORTED_RVA: 0x4b76618
        private void UpdateShaderData()
        {
            Shader.SetGlobalTexture(MainTextureID, mainTexture);
            Shader.SetGlobalTexture(DetailsTextureID, detailsTexture);
            Shader.SetGlobalColor(MainTextureDarkColorID, mainTextureDarkColor);
            Shader.SetGlobalColor(MainTextureLightColorID, mainTextureLightColor);
            Shader.SetGlobalColor(DetailsTextureDarkColorID, detailsTextureDarkColor);
            Shader.SetGlobalColor(DetailsTextureLightColorID, detailsTextureLightColor);
            Shader.SetGlobalColor(SpecularColorID, specularColor);
            Shader.SetGlobalColor(FresnelColorID, fresnelColor);
            Shader.SetGlobalFloat(SnowflakesPowerID, snowflakesPower);
            Shader.SetGlobalFloat(SnowflakesSpeedID, snowflakesSpeed);
            Shader.SetGlobalVector(MainTextureScaleID, new Vector4(snowScale.x, snowScale.y, snowOffset.x, snowOffset.y));
            Shader.SetGlobalVector(DetailsTextureScaleID, new Vector4(detailsScale.x, detailsScale.y, detailsOffset.x, detailsOffset.y));
        }

        // PORTED_RVA: 0x4b76760
        public CoverageSystem()
        {
        }
    }
}
