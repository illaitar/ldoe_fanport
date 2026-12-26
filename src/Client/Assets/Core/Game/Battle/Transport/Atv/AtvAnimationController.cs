// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.AtvAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public abstract class AtvAnimationController : global::Assets.Core.Game.Battle.Transport.TransportAnimationController
    {
        protected global::Client.Game.Battle.Transport.DynamicParams.AtvDynamicParameters _dynamicParameters;
        private static readonly int MainTexSt;
        private global::UnityEngine.MaterialPropertyBlock _propertyBlock;

        // PORTED_RVA: 0x4a662f0
        static AtvAnimationController()
        {
            MainTexSt = global::UnityEngine.Shader.PropertyToID("_MainTex_ST");
        }

        // PORTED_RVA: 0x4a6616c
        protected override void OnInit()
        {
            _propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            _dynamicParameters = (global::Client.Game.Battle.Transport.DynamicParams.AtvDynamicParameters)_model.DynamicParameters;
        }

        // PORTED_RVA: 0x4a66230
        protected void UpdateTrackMaterial(global::UnityEngine.Renderer trackRenderer, float newTrackTextureOffset)
        {
            trackRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetVector(MainTexSt, new global::UnityEngine.Vector4(1f, 1f, 0f, newTrackTextureOffset));
            trackRenderer.SetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x4a662ec
        protected AtvAnimationController()
        {
        }
    }
}
