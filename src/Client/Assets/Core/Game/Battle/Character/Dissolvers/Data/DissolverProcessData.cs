// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.Data
{
    public class DissolverProcessData
    {
        public class RendererData
        {
            // PORTED_RVA: 0x4bded2c
            public global::UnityEngine.Renderer Renderer { get; }

            // PORTED_RVA: 0x4bded34
            public string[] ShaderKeywords { get; }

            // PORTED_RVA: 0x4bded3c
            public global::UnityEngine.Material Material { get; }

            // PORTED_RVA: 0x4bded44
            public global::UnityEngine.Texture Texture { get; }

            // PORTED_RVA: 0x4bded4c
            public global::UnityEngine.Texture MaskTexture { get; }

            // PORTED_RVA: 0x4bded54
            public global::UnityEngine.Vector4 ColorR { get; }

            // PORTED_RVA: 0x4bded60
            public global::UnityEngine.Vector4 ColorG { get; }

            // PORTED_RVA: 0x4bded6c
            public global::UnityEngine.MaterialPropertyBlock MaterialPropertyBlock { get; }

            // PORTED_RVA: 0x4bded74
            // PORTED_RVA: 0x4bded7c
            public global::UnityEngine.Material DissolveMaterialInstance { get; set; }

            // PORTED_RVA: 0x4bdebec
            public RendererData(global::UnityEngine.Renderer renderer, string[] shaderKeywords, global::UnityEngine.Material material, global::UnityEngine.Texture texture, global::UnityEngine.Texture maskTexture, global::UnityEngine.Vector4 colorR, global::UnityEngine.Vector4 colorG)
            {
                Renderer = renderer;
                ShaderKeywords = shaderKeywords;
                Material = material;
                Texture = texture;
                MaskTexture = maskTexture;
                ColorR = colorR;
                ColorG = colorG;
                MaterialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            }
        }

        // PORTED_RVA: 0x4bdebbc
        // PORTED_RVA: 0x4bdebc4
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData.RendererData> Renderers { get; private set; } = new global::System.Collections.Generic.List<RendererData>();

        // PORTED_RVA: 0x4bdebcc
        // PORTED_RVA: 0x4bdebd4
        public float StartTransparencyValue { get; private set; } = 1f;

        // PORTED_RVA: 0x4bdebdc
        // PORTED_RVA: 0x4bdebe4
        public float CurrentTransparencyValue { get; private set; } = 1f;

        // PORTED_RVA: 0x4bde858
        public void SetRenderers(global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers)
        {
            DestroyRenderersData();
            Renderers.Clear();
            for (int i = 0; i < renderers.Count; i++)
            {
                global::UnityEngine.Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
                if (!global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.ShaderIsAppropriate(sharedMaterial))
                {
                    continue;
                }

                Renderers.Add(new RendererData(
                    renderer,
                    sharedMaterial.shader.keywordSpace.keywordNames,
                    sharedMaterial,
                    sharedMaterial.GetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MainTexPropertyName),
                    sharedMaterial.GetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskTexPropertyName),
                    sharedMaterial.GetColor(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskColorRName),
                    sharedMaterial.GetColor(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskColorGName)));
            }
        }

        // PORTED_RVA: 0x4bdcc14
        public void DestroyRenderersData()
        {
            for (int i = 0; i < Renderers.Count; i++)
            {
                if (Renderers[i].DissolveMaterialInstance != null)
                {
                    global::UnityEngine.Object.Destroy(Renderers[i].DissolveMaterialInstance);
                }
            }
        }

        // PORTED_RVA: 0x4bde470
        public void SetCurrentTransparencyValue(float transparencyValue)
        {
            CurrentTransparencyValue = transparencyValue;
        }

        // PORTED_RVA: 0x4bded24
        public void SetStartTransparencyValue(float transparencyValue)
        {
            StartTransparencyValue = transparencyValue;
        }

        // PORTED_RVA: 0x4bdc8a0
        public DissolverProcessData()
        {
        }
    }
}
