// PORTED_CLASS: Client.Game.Battle.Transport.Atv.PreviewAtvRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Battle.Transport.Atv
{
    public class PreviewAtvRendererController : global::Assets.Core.Game.Battle.Transport.Atv.AtvRendererController, global::Assets.Core.Game.Battle.Transport.IPreviewTransportRendererController
    {
        private static readonly int Dirtiness;
        private static readonly int DirtColor;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.ParticularPreviewRenderer> ParticularPreviewRenderers;
        private readonly global::UnityEngine.Color _dirtColor = new global::UnityEngine.Color(0.15686275f, 0.1254902f, 0.09019608f, 0f);

        // PORTED_RVA: 0x5252480
        static PreviewAtvRendererController()
        {
            Dirtiness = global::UnityEngine.Shader.PropertyToID("_Dirtiness");
            DirtColor = global::UnityEngine.Shader.PropertyToID("_DirtColor");
        }

        // PORTED_RVA: 0x52521bc
        public override void OnSetTransportView(string viewKey, string textureKey)
        {
            global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view = _viewContainer.GetTransportViewAsset(_manager.LoadManager, viewKey);
            global::UnityEngine.Texture2D paintTexture = _viewContainer.GetTexture(textureKey);
            _renderer.sharedMesh = view.Mesh;
            SetTextures(view, paintTexture);
            _materialPropertyBlock.SetFloat(Dirtiness, 0f);
            _materialPropertyBlock.SetColor(DirtColor, _dirtColor);
            SetMaterialBlockDelayed(view);
            SetAdditionalRenderers(view);
        }

        // PORTED_RVA: 0x52522f0
        public void SetNormalMaterials()
        {
            if (ParticularPreviewRenderers == null)
            {
                return;
            }

            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.ParticularPreviewRenderer renderer in ParticularPreviewRenderers)
            {
                renderer.SetNormalMaterial();
            }
        }

        // PORTED_RVA: 0x525241c
        public PreviewAtvRendererController()
        {
        }
    }
}
