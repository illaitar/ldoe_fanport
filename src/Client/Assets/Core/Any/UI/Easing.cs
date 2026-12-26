// PORTED_CLASS: Assets.Core.Any.UI.Easing
using UnityEngine;

namespace Assets.Core.Any.UI
{
    public static class Easing
    {
        // PORTED_RVA: 0x53324d4
        public static EasingFunction Get(Ease type)
        {
            switch (type)
            {
                case Ease.Linear: return linear;
                case Ease.InBack: return inBack;
                case Ease.InBounce: return inBounce;
                case Ease.InCirc: return inCirc;
                case Ease.InCubic: return inCubic;
                case Ease.InElastic: return inElastic;
                case Ease.InExpo: return inExpo;
                case Ease.InQuad: return inQuad;
                case Ease.InQuart: return inQuart;
                case Ease.InQuint: return inQuint;
                case Ease.InSine: return inSine;
                case Ease.OutBack: return outBack;
                case Ease.OutBounce: return outBounce;
                case Ease.OutCirc: return outCirc;
                case Ease.OutCubic: return outCubic;
                case Ease.OutElastic: return outElastic;
                case Ease.OutExpo: return outExpo;
                case Ease.OutQuad: return outQuad;
                case Ease.OutQuart: return outQuart;
                case Ease.OutQuint: return outQuint;
                case Ease.OutSine: return outSine;
                case Ease.InOutBack: return inOutBack;
                case Ease.InOutBounce: return inOutBounce;
                case Ease.InOutCirc: return inOutCirc;
                case Ease.InOutCubic: return inOutCubic;
                case Ease.InOutElastic: return inOutElastic;
                case Ease.InOutExpo: return inOutExpo;
                case Ease.InOutQuad: return inOutQuad;
                case Ease.InOutQuart: return inOutQuart;
                case Ease.InOutQuint: return inOutQuint;
                case Ease.InOutSine: return inOutSine;
                default: return linear;
            }

            // PORTED_RVA: 0x533284c
            float linear(float t) => t;

            // PORTED_RVA: 0x5332850
            float inBack(float t) => t * t * t - t * Mathf.Sin(t * Mathf.PI);

            // PORTED_RVA: 0x533288c
            float outBack(float t)
            {
                float f = 1f - t;
                return 1f - (f * f * f - f * Mathf.Sin(f * Mathf.PI));
            }

            // PORTED_RVA: 0x53328d4
            float inOutBack(float t)
            {
                if (t < 0.5f)
                {
                    float f = 2f * t;
                    return 0.5f * (f * f * f - f * Mathf.Sin(f * Mathf.PI));
                }
                else
                {
                    float f = 1f - (2f * t - 1f);
                    return 0.5f * (1f - (f * f * f - f * Mathf.Sin(f * Mathf.PI))) + 0.5f;
                }
            }

            // PORTED_RVA: 0x533297c
            float inBounce(float t) => 1f - outBounce(1f - t);

            // PORTED_RVA: 0x53329ac
            float outBounce(float t)
            {
                if (t < 4f / 11f)
                {
                    return 121f * t * t / 16f;
                }
                if (t < 8f / 11f)
                {
                    return 9.075f * t * t - 9.9f * t + 3.4f;
                }
                if (t < 0.9f)
                {
                    return 12.066482f * t * t - 19.635458f * t + 8.898061f;
                }
                return 10.8f * t * t - 20.52f * t + 10.72f;
            }

            // PORTED_RVA: 0x5332a58
            float inOutBounce(float t)
            {
                if (t < 0.5f)
                {
                    return 0.5f * inBounce(t * 2f);
                }
                return 0.5f * outBounce(t * 2f - 1f) + 0.5f;
            }

            // PORTED_RVA: 0x5332aac
            float inCirc(float t) => 1f - Mathf.Sqrt(1f - t * t);

            // PORTED_RVA: 0x5332ae4
            float outCirc(float t) => Mathf.Sqrt((2f - t) * t);

            // PORTED_RVA: 0x5332b10
            float inOutCirc(float t)
            {
                if (t < 0.5f)
                {
                    return 0.5f * (1f - Mathf.Sqrt(1f - 4f * (t * t)));
                }
                return 0.5f * (Mathf.Sqrt(-(2f * t - 3f) * (2f * t - 1f)) + 1f);
            }

            // PORTED_RVA: 0x5332b84
            float inCubic(float t) => t * t * t;

            // PORTED_RVA: 0x5332b90
            float outCubic(float t)
            {
                float f = t - 1f;
                return f * f * f + 1f;
            }

            // PORTED_RVA: 0x5332ba4
            float inOutCubic(float t)
            {
                if (t < 0.5f)
                {
                    return 4f * t * t * t;
                }
                float f = 2f * t - 2f;
                return 0.5f * f * f * f + 1f;
            }

            // PORTED_RVA: 0x5332bd4
            float inElastic(float t) => Mathf.Sin(13f * (Mathf.PI / 2f) * t) * Mathf.Pow(2f, 10f * (t - 1f));

            // PORTED_RVA: 0x5332c20
            float outElastic(float t) => Mathf.Sin(-13f * (Mathf.PI / 2f) * (t + 1f)) * Mathf.Pow(2f, -10f * t) + 1f;

            // PORTED_RVA: 0x5332c74
            float inOutElastic(float t)
            {
                if (t < 0.5f)
                {
                    return 0.5f * Mathf.Sin(13f * (Mathf.PI / 2f) * (2f * t)) * Mathf.Pow(2f, 10f * (2f * t - 1f));
                }
                return 0.5f * (Mathf.Sin(-13f * (Mathf.PI / 2f) * (2f * t - 1f + 1f)) * Mathf.Pow(2f, -10f * (2f * t - 1f)) + 2f);
            }

            // PORTED_RVA: 0x5332cc8
            float inExpo(float t) => Mathf.Approximately(t, 0f) ? t : Mathf.Pow(2f, 10f * (t - 1f));

            // PORTED_RVA: 0x5332d74
            float outExpo(float t) => Mathf.Approximately(t, 1f) ? t : 1f - Mathf.Pow(2f, -10f * t);

            // PORTED_RVA: 0x5332e24
            float inOutExpo(float t)
            {
                if (Mathf.Approximately(t, 0f) || Mathf.Approximately(t, 1f))
                {
                    return t;
                }
                if (t < 0.5f)
                {
                    return 0.5f * Mathf.Pow(2f, 20f * t - 10f);
                }
                return -0.5f * Mathf.Pow(2f, -20f * t + 10f) + 1f;
            }

            // PORTED_RVA: 0x5332f50
            float inQuad(float t) => t * t;

            // PORTED_RVA: 0x5332f58
            float outQuad(float t) => -(t * (t - 2f));

            // PORTED_RVA: 0x5332f6c
            float inOutQuad(float t)
            {
                if (t < 0.5f)
                {
                    return 2f * t * t;
                }
                return -2f * t * t + 4f * t - 1f;
            }

            // PORTED_RVA: 0x5332f98
            float inQuart(float t) => t * t * t * t;

            // PORTED_RVA: 0x5332fa8
            float outQuart(float t)
            {
                float f = t - 1f;
                return f * f * f * (1f - t) + 1f;
            }

            // PORTED_RVA: 0x5332fc4
            float inOutQuart(float t)
            {
                if (t < 0.5f)
                {
                    return 8f * t * t * t * t;
                }
                float f = t - 1f;
                return -8f * f * f * f * f + 1f;
            }

            // PORTED_RVA: 0x5332ff4
            float inQuint(float t) => t * t * t * t * t;

            // PORTED_RVA: 0x5333008
            float outQuint(float t)
            {
                float f = t - 1f;
                return f * f * f * f * f + 1f;
            }

            // PORTED_RVA: 0x5333020
            float inOutQuint(float t)
            {
                if (t < 0.5f)
                {
                    return 16f * t * t * t * t * t;
                }
                float f = 2f * t - 2f;
                return 0.5f * f * f * f * f * f + 1f;
            }

            // PORTED_RVA: 0x5333068
            float inSine(float t) => Mathf.Sin((t - 1f) * (Mathf.PI / 2f)) + 1f;

            // PORTED_RVA: 0x5333090
            float outSine(float t) => Mathf.Sin(t * (Mathf.PI / 2f));

            // PORTED_RVA: 0x53330a4
            float inOutSine(float t) => 0.5f * (1f - Mathf.Cos(t * Mathf.PI));
        }
    }
}
