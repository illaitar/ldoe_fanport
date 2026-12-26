// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.PreviewMotorcycleRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class PreviewMotorcycleRendererController : global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleRendererController, global::Assets.Core.Game.Battle.Transport.IPreviewTransportRendererController
    {
        private static readonly int Dirtiness;
        private static readonly int DirtColor;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.ParticularPreviewRenderer> ParticularPreviewRenderers;
        private readonly global::UnityEngine.Color _dirtColor = new global::UnityEngine.Color(40f / 255f, 32f / 255f, 23f / 255f, 0f);

        // PORTED_RVA: 0x4a5eba8
        public override void OnSetTransportView(string viewKey, string textureKey)
        {
            global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset transportViewAsset = _viewContainer.GetTransportViewAsset(_manager.LoadManager, viewKey);
            global::UnityEngine.Texture2D texture = _viewContainer.GetTexture(textureKey);
            _renderer.sharedMesh = transportViewAsset.Mesh;
            SetTextures(transportViewAsset, texture);
            _materialPropertyBlock.SetFloat(Dirtiness, 0f);
            _materialPropertyBlock.SetColor(DirtColor, _dirtColor);
            SetMaterialBlockDelayed(transportViewAsset);
            SetAdditionalRenderers(transportViewAsset);
        }

        // PORTED_RVA: 0x4a5ecc8
        public void SetNormalMaterials()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.ParticularPreviewRenderer particularPreviewRenderer in ParticularPreviewRenderers)
            {
                particularPreviewRenderer.SetNormalMaterial();
            }
        }

        // PORTED_RVA: 0x4a5edf0
        public PreviewMotorcycleRendererController()
        {
        }

        // PORTED_RVA: 0x4a5ee50
        static PreviewMotorcycleRendererController()
        {
            Dirtiness = global::UnityEngine.Shader.PropertyToID("_Dirtiness");
            DirtColor = global::UnityEngine.Shader.PropertyToID("_DirtColor");
        }
    }
}
