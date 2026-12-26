// PORTED_CLASS: Assets.ContentAddressable.Atlases.UI.GradientImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Assets.ContentAddressable.Atlases.UI
{
    public class GradientImage : Image
    {
        public enum GradientDirection
        {
            LeftToRight = 0,
            RightToLeft = 1,
            BottomToTop = 2,
            TopToBottom = 3,
        }

        [Header("Gradient")]
        [SerializeField]
        protected Gradient _gradient;

        [SerializeField]
        protected GradientDirection _direction;

        public Gradient Gradient
        {
            // PORTED_RVA: 0x53c9588
            get => _gradient;
            // PORTED_RVA: 0x53c9590
            set
            {
                if (_gradient != value)
                {
                    _gradient = value;
                    SetVerticesDirty();
                }
            }
        }

        public GradientDirection Direction
        {
            // PORTED_RVA: 0x53c95cc
            get => _direction;
            // PORTED_RVA: 0x53c95d4
            set
            {
                if (_direction != value)
                {
                    _direction = value;
                    SetVerticesDirty();
                }
            }
        }

        // PORTED_RVA: 0x53ca398
        public GradientImage()
        {
        }

        // PORTED_RVA: 0x53c95fc
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            using IEnumerator<(float, Color)> enumerator = EnumerateGradient(_gradient).GetEnumerator();
            if (!enumerator.MoveNext())
            {
                return;
            }

            Rect rect = GetDrawingRect();
            Color baseColor = color;
            (float prevTime, Color prevColor) = enumerator.Current;

            while (enumerator.MoveNext())
            {
                (float curTime, Color curColor) = enumerator.Current;

                float xMin;
                float xMax;
                float yMin;
                float yMax;
                Color bl;
                Color tl;
                Color tr;
                Color br;

                switch (_direction)
                {
                    case GradientDirection.LeftToRight:
                        xMin = prevTime;
                        xMax = curTime;
                        yMin = 0f;
                        yMax = 1f;
                        bl = prevColor * baseColor;
                        tl = prevColor * baseColor;
                        tr = curColor * baseColor;
                        br = curColor * baseColor;
                        break;
                    case GradientDirection.RightToLeft:
                        xMin = 1f - curTime;
                        xMax = 1f - prevTime;
                        yMin = 0f;
                        yMax = 1f;
                        bl = curColor * baseColor;
                        tl = curColor * baseColor;
                        tr = prevColor * baseColor;
                        br = prevColor * baseColor;
                        break;
                    case GradientDirection.BottomToTop:
                        xMin = 0f;
                        xMax = 1f;
                        yMin = prevTime;
                        yMax = curTime;
                        bl = prevColor * baseColor;
                        tl = curColor * baseColor;
                        tr = curColor * baseColor;
                        br = prevColor * baseColor;
                        break;
                    case GradientDirection.TopToBottom:
                        xMin = 0f;
                        xMax = 1f;
                        yMin = 1f - curTime;
                        yMax = 1f - prevTime;
                        bl = curColor * baseColor;
                        tl = prevColor * baseColor;
                        tr = prevColor * baseColor;
                        br = curColor * baseColor;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(_direction));
                }

                int vertCount = vh.currentVertCount;
                Vector2 n0 = new Vector2(xMin, yMin);
                Vector2 n1 = new Vector2(xMin, yMax);
                Vector2 n2 = new Vector2(xMax, yMax);
                Vector2 n3 = new Vector2(xMax, yMin);

                vh.AddVert(Rect.NormalizedToPoint(rect, n0), bl, GetUVForNormalizedPosition(n0));
                vh.AddVert(Rect.NormalizedToPoint(rect, n1), tl, GetUVForNormalizedPosition(n1));
                vh.AddVert(Rect.NormalizedToPoint(rect, n2), tr, GetUVForNormalizedPosition(n2));
                vh.AddVert(Rect.NormalizedToPoint(rect, n3), br, GetUVForNormalizedPosition(n3));

                vh.AddTriangle(vertCount, vertCount + 1, vertCount + 2);
                vh.AddTriangle(vertCount + 2, vertCount + 3, vertCount);

                prevTime = curTime;
                prevColor = curColor;
            }
        }

        // PORTED_RVA: 0x53ca014
        private Rect GetDrawingRect()
        {
            Rect rect = GetPixelAdjustedRect();
            if (preserveAspect)
            {
                float spriteW;
                float spriteH;
                if (overrideSprite != null)
                {
                    Rect spriteRect = overrideSprite.rect;
                    spriteW = spriteRect.width;
                    spriteH = spriteRect.height;
                }
                else
                {
                    Texture tex = material != null ? material.mainTexture : null;
                    if (tex == null)
                    {
                        return rect;
                    }

                    spriteW = tex.width;
                    spriteH = tex.height;
                }

                if (spriteH > 0f && spriteW > 0f && rect.width > 0f && rect.height > 0f)
                {
                    float spriteRatio = spriteW / spriteH;
                    float rectRatio = rect.width / rect.height;
                    if (spriteRatio > rectRatio)
                    {
                        float oldH = rect.height;
                        rect.height = rect.width / spriteRatio;
                        rect.y += (oldH - rect.height) * 0.5f;
                    }
                    else
                    {
                        float oldW = rect.width;
                        rect.width = rect.height * spriteRatio;
                        rect.x += (oldW - rect.width) * 0.5f;
                    }
                }
            }

            return rect;
        }

        // PORTED_RVA: 0x53ca288
        private Vector2 GetUVForNormalizedPosition(Vector2 position)
        {
            if (overrideSprite != null)
            {
                Vector4 uv = DataUtility.GetOuterUV(overrideSprite);
                return new Vector2(Mathf.Lerp(uv.x, uv.z, position.x), Mathf.Lerp(uv.y, uv.w, position.y));
            }

            return position;
        }

        // PORTED_RVA: 0x53c9f94
        public static IEnumerable<(float, Color)> EnumerateGradient(Gradient gradient)
        {
            if (gradient == null)
            {
                yield break;
            }

            float lastColorTime = 0f;
            float lastAlphaTime = 0f;
            yield return (0f, gradient.Evaluate(0f));

            GradientColorKey[] colorKeys = gradient.colorKeys;
            GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
            int colorIndex = colorKeys[0].time == 0f ? 1 : 0;
            int alphaIndex = alphaKeys[0].time == 0f ? 1 : 0;

            while (colorIndex < colorKeys.Length && alphaIndex < alphaKeys.Length)
            {
                lastColorTime = colorKeys[colorIndex].time;
                lastAlphaTime = alphaKeys[alphaIndex].time;

                if (lastAlphaTime == lastColorTime)
                {
                    colorIndex++;
                    alphaIndex++;
                    yield return (lastColorTime, gradient.Evaluate(lastColorTime));
                }
                else if (lastColorTime <= lastAlphaTime)
                {
                    colorIndex++;
                    yield return (lastColorTime, gradient.Evaluate(lastColorTime));
                }
                else
                {
                    alphaIndex++;
                    yield return (lastAlphaTime, gradient.Evaluate(lastAlphaTime));
                }
            }

            if (lastColorTime < 1f || lastAlphaTime < 1f)
            {
                yield return (1f, gradient.Evaluate(1f));
            }
        }
    }
}
