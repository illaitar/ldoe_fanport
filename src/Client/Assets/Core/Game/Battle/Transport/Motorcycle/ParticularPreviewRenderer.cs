// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.ParticularPreviewRenderer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    [global::System.Serializable]
    public sealed class ParticularPreviewRenderer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer _renderer;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Material _defaultMaterial;

        // PORTED_RVA: 0x4a5eb80
        public void SetNormalMaterial()
        {
            _renderer.material = _defaultMaterial;
        }

        // PORTED_RVA: 0x4a5eba0
        public ParticularPreviewRenderer()
        {
        }
    }
}
