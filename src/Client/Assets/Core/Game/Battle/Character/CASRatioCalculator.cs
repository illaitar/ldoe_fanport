// PORTED_CLASS: Assets.Core.Game.Battle.Character.CASRatioCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CASRatioCalculator : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.AspectRatioFitter _imageFitter;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.AspectRatioFitter _uvFitter;

        // PORTED_RVA: 0x4bc2dc0
        public void UpdateAspectRatio(global::UnityEngine.Texture newTexture)
        {
            UpdateAspectRatio(newTexture.width, newTexture.height);
        }

        // PORTED_RVA: 0x4bc2e14
        public void UpdateAspectRatio(int width, int height)
        {
            if (height <= 0)
            {
                return;
            }

            _imageFitter.aspectRatio = (float)width / height;
            _uvFitter.aspectRatio = _imageFitter.aspectRatio;
        }

        // PORTED_RVA: 0x4bc2e6c
        public CASRatioCalculator()
        {
        }
    }
}
