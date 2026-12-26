// PORTED_CLASS: Assets.Core.Any.TrailAppearance
using UnityEngine;

namespace Assets.Core.Any
{
    internal sealed class TrailAppearance
    {
        public readonly TrailRenderer Trail;
        private readonly float _originalWidth;
        private readonly Gradient _originalGradient;
        private Gradient _fadedGradient;
        private GradientAlphaKey[] _originalAlphaKeys;
        private GradientAlphaKey[] _fadedAlphaKeys;
        private float _alphaMultiplier = 1f;
        private float _widthMultiplier = 1f;

        // PORTED_RVA: 0x532d284
        public TrailAppearance(TrailRenderer trail)
        {
            Trail = trail;
            _originalWidth = Trail.widthMultiplier;
            _originalGradient = Trail.colorGradient;
        }

        // PORTED_RVA: 0x532d2f8
        public void Fade(float alphaMultiplier, float widthMultiplier, bool alpha, bool width)
        {
            if (Trail == null)
            {
                return;
            }

            if (alpha && _alphaMultiplier != alphaMultiplier)
            {
                if (_fadedGradient == null)
                {
                    _originalAlphaKeys = _originalGradient.alphaKeys;
                    _fadedAlphaKeys = (GradientAlphaKey[])_originalAlphaKeys.Clone();
                    _fadedGradient = new Gradient();
                    _fadedGradient.SetKeys(_originalGradient.colorKeys, _originalAlphaKeys);
                    _fadedGradient.mode = _originalGradient.mode;
                    _fadedGradient.colorSpace = _originalGradient.colorSpace;
                }

                for (int i = 0; i < _originalAlphaKeys.Length; i++)
                {
                    _fadedAlphaKeys[i].alpha = _originalAlphaKeys[i].alpha * alphaMultiplier;
                }

                _fadedGradient.alphaKeys = _fadedAlphaKeys;
                Trail.colorGradient = _fadedGradient;
                _alphaMultiplier = alphaMultiplier;
            }

            if (width && _widthMultiplier != widthMultiplier)
            {
                Trail.widthMultiplier = _originalWidth * widthMultiplier;
                _widthMultiplier = widthMultiplier;
            }
        }

        // PORTED_RVA: 0x532d5cc
        public void Restore()
        {
            if (Trail == null)
            {
                return;
            }

            if (_widthMultiplier != 1f)
            {
                Trail.widthMultiplier = _originalWidth;
                _widthMultiplier = 1f;
            }

            if (_alphaMultiplier != 1f)
            {
                Trail.colorGradient = _originalGradient;
                _alphaMultiplier = 1f;
            }
        }
    }
}
