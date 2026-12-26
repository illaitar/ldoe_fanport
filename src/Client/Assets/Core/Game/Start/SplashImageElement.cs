// PORTED_CLASS: Assets.Core.Game.Start.SplashImageElement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public class SplashImageElement : VisualElement
    {
        [Serializable]
        public new class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            [SerializeField]
            private float FadeFraction;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags FadeFraction_UxmlAttributeFlags;

            // PORTED_RVA: 0x481812c
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("FadeFraction", "fade-fraction", null, Array.Empty<string>())
                });
            }

            // PORTED_RVA: 0x48182e0
            public override object CreateInstance()
            {
                return new SplashImageElement();
            }

            // PORTED_RVA: 0x4818330
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                SplashImageElement element = (SplashImageElement)obj;
                if (ShouldWriteAttributeValue(FadeFraction_UxmlAttributeFlags))
                {
                    element.FadeFraction = FadeFraction;
                }
            }

            // PORTED_RVA: 0x4818440
            public UxmlSerializedData()
            {
            }
        }

        private static readonly float[] Ys = new float[4];
        private static readonly float[] Vs = new float[4];
        private static readonly byte[] Alphas = new byte[] { 0, byte.MaxValue, byte.MaxValue, 0 };
        private Sprite _sprite;

        // PORTED_RVA: 0x48176c8
        // PORTED_RVA: 0x48176d0
        public float FadeFraction { get; set; } = 0.14f;

        public Sprite Sprite
        {
            // PORTED_RVA: 0x48176d8
            get => _sprite;
            // PORTED_RVA: 0x48176e0
            set
            {
                if (_sprite == value)
                {
                    return;
                }

                _sprite = value;
                MarkDirtyRepaint();
            }
        }

        // PORTED_RVA: 0x481777c
        public SplashImageElement()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
        }

        // PORTED_RVA: 0x4817888
        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            Rect rect = contentRect;
            if (_sprite == null || rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            Rect drawRect = FitPreservingAspect(rect, _sprite.rect.size);
            Vector4 uv = DataUtility.GetOuterUV(_sprite);
            float fade = drawRect.height * FadeFraction;
            Ys[0] = drawRect.y;
            Ys[1] = drawRect.y + fade;
            Ys[2] = drawRect.y + drawRect.height - fade;
            Ys[3] = drawRect.y + drawRect.height;
            float uvFade = FadeFraction * (uv.w - uv.y);
            Vs[0] = uv.w;
            Vs[1] = uv.w - uvFade;
            Vs[2] = uv.y + uvFade;
            Vs[3] = uv.y;
            MeshWriteData mesh = mgc.Allocate(8, 18, _sprite.texture);
            Color32 baseColor = resolvedStyle.unityBackgroundImageTintColor;
            for (int i = 0; i < 4; i++)
            {
                Color32 tint = baseColor;
                tint.a = (byte)(resolvedStyle.unityBackgroundImageTintColor.a * Alphas[i]);
                mesh.SetNextVertex(new Vertex
                {
                    position = new Vector3(drawRect.x, Ys[i], Vertex.nearZ),
                    tint = tint,
                    uv = new Vector2(uv.x, Vs[i])
                });
                mesh.SetNextVertex(new Vertex
                {
                    position = new Vector3(drawRect.x + drawRect.width, Ys[i], Vertex.nearZ),
                    tint = tint,
                    uv = new Vector2(uv.z, Vs[i])
                });
            }

            for (int i = 0; i < 3; i++)
            {
                ushort v = (ushort)(i * 2);
                mesh.SetNextIndex(v);
                mesh.SetNextIndex((ushort)(v + 1));
                mesh.SetNextIndex((ushort)(v + 3));
                mesh.SetNextIndex((ushort)(v + 3));
                mesh.SetNextIndex((ushort)(v + 2));
                mesh.SetNextIndex(v);
            }
        }

        // PORTED_RVA: 0x4817f3c
        private static Rect FitPreservingAspect(Rect rect, Vector2 size)
        {
            if (size.x <= 0f || size.y <= 0f)
            {
                return rect;
            }

            float imgAspect = size.x / size.y;
            float rectAspect = rect.width / rect.height;
            if (imgAspect > rectAspect)
            {
                float newHeight = rect.width / imgAspect;
                rect.y += (rect.height - newHeight) * 0.5f;
                rect.height = newHeight;
            }
            else
            {
                float newWidth = rect.height * imgAspect;
                rect.x += (rect.width - newWidth) * 0.5f;
                rect.width = newWidth;
            }

            return rect;
        }
    }
}
