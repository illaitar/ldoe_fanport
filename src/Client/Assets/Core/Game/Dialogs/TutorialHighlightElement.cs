// PORTED_CLASS: Assets.Core.Game.Dialogs.TutorialHighlightElement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TutorialHighlightElement : VisualElement
    {
        private readonly struct Track
        {
            private readonly Vector2[] _keys;

            // PORTED_RVA: 0x4d4f400
            public Track(Vector2[] keys)
            {
                _keys = keys;
            }

            // PORTED_RVA: 0x4d4e6e8
            public float Evaluate(float timeSeconds)
            {
                if (_keys == null || _keys.Length == 0)
                {
                    return 1f;
                }

                if (timeSeconds <= _keys[0].x)
                {
                    return _keys[0].y;
                }

                int lastIndex = _keys.Length - 1;
                if (timeSeconds >= _keys[lastIndex].x)
                {
                    return _keys[lastIndex].y;
                }

                for (int i = 1; i <= lastIndex; i++)
                {
                    float endX = _keys[i].x;
                    if (timeSeconds <= endX)
                    {
                        float startX = _keys[i - 1].x;
                        float span = endX - startX;
                        float endY = _keys[i].y;
                        if (span <= 0f)
                        {
                            return endY;
                        }

                        float t = (timeSeconds - startX) / span;
                        float startY = _keys[i - 1].y;
                        return startY + t * t * (3f - 2f * t) * (endY - startY);
                    }
                }

                return _keys[lastIndex].y;
            }
        }

        private sealed class HighlightLayer : VisualElement
        {
            private const int CellCount = 8;

            private static readonly CustomStyleProperty<Sprite> HollowSpriteProperty;
            private static readonly CustomStyleProperty<float> HollowSliceScaleProperty;
            private static readonly float[] Xs;
            private static readonly float[] Ys;
            private static readonly float[] Us;
            private static readonly float[] Vs;

            private Sprite _sprite;
            private float _sliceScale;
            private Color _tint;

            // PORTED_RVA: 0x4d4fd90
            static HighlightLayer()
            {
                HollowSpriteProperty = new CustomStyleProperty<Sprite>("--hollow-sprite");
                HollowSliceScaleProperty = new CustomStyleProperty<float>("--hollow-slice-scale");
                Xs = new float[4];
                Ys = new float[4];
                Us = new float[4];
                Vs = new float[4];
            }

            // PORTED_RVA: 0x4d4d4e0
            public HighlightLayer()
            {
                _sliceScale = 1f;
                _tint = Color.white;
                RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
                generateVisualContent += OnGenerateVisualContent;
            }

            // PORTED_RVA: 0x4d4f408
            private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
            {
                if (evt == null)
                {
                    return;
                }

                ICustomStyle customStyle = evt.customStyle;
                if (customStyle == null)
                {
                    return;
                }

                _sprite = customStyle.TryGetValue(HollowSpriteProperty, out Sprite sprite) ? sprite : null;
                _sliceScale = customStyle.TryGetValue(HollowSliceScaleProperty, out float sliceScale) ? sliceScale : 1f;
                _tint = resolvedStyle.unityBackgroundImageTintColor;
                MarkDirtyRepaint();
            }

            // PORTED_RVA: 0x4d4f684
            private void OnGenerateVisualContent(MeshGenerationContext mgc)
            {
                Rect rect = contentRect;
                if (_sprite == null || rect.width <= 0f || rect.height <= 0f)
                {
                    return;
                }

                Vector4 border = _sprite.border * _sliceScale;
                Vector4 outerUv = DataUtility.GetOuterUV(_sprite);
                Vector4 innerUv = DataUtility.GetInnerUV(_sprite);

                float scaleX = Mathf.Min(1f, rect.width / Mathf.Max(border.x + border.z, 0.0001f));
                float scaleY = Mathf.Min(1f, rect.height / Mathf.Max(border.y + border.w, 0.0001f));

                Xs[0] = rect.x;
                Xs[1] = rect.x + border.x * scaleX;
                Xs[2] = rect.x + rect.width - border.z * scaleX;
                Xs[3] = rect.x + rect.width;

                Ys[0] = rect.y;
                Ys[1] = rect.y + border.w * scaleY;
                Ys[2] = rect.y + rect.height - border.y * scaleY;
                Ys[3] = rect.y + rect.height;

                Us[0] = outerUv.x;
                Us[1] = innerUv.x;
                Us[2] = innerUv.z;
                Us[3] = outerUv.z;

                Vs[0] = outerUv.w;
                Vs[1] = innerUv.w;
                Vs[2] = innerUv.y;
                Vs[3] = outerUv.y;

                MeshWriteData mesh = mgc.Allocate(32, 48, _sprite.texture);
                Color32 tint = _tint;
                int vertexOffset = 0;

                for (int row = 0; row < 3; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        if (row == 1 && col == 1)
                        {
                            continue;
                        }

                        SetVertex(mesh, col, row + 1, tint);
                        SetVertex(mesh, col, row, tint);
                        SetVertex(mesh, col + 1, row, tint);
                        SetVertex(mesh, col + 1, row + 1, tint);

                        mesh.SetNextIndex((ushort)vertexOffset);
                        mesh.SetNextIndex((ushort)(vertexOffset + 1));
                        mesh.SetNextIndex((ushort)(vertexOffset + 2));
                        mesh.SetNextIndex((ushort)(vertexOffset + 2));
                        mesh.SetNextIndex((ushort)(vertexOffset + 3));
                        mesh.SetNextIndex((ushort)vertexOffset);

                        vertexOffset += 4;
                    }
                }
            }

            // PORTED_RVA: 0x4d4fc00
            private static void SetVertex(MeshWriteData mesh, int column, int row, Color32 tint)
            {
                mesh.SetNextVertex(new Vertex
                {
                    position = new Vector3(Xs[column], Ys[row], Vertex.nearZ),
                    tint = tint,
                    uv = new Vector2(Us[column], Vs[row])
                });
            }
        }

        private readonly struct LayerTracks
        {
            public readonly Track Scale;
            public readonly Track Alpha;

            // PORTED_RVA: 0x4d4f3cc
            public LayerTracks(Track scale, Track alpha)
            {
                Scale = scale;
                Alpha = alpha;
            }
        }

        private const string RootClass = "tutorial-highlight";
        private const string LayerClass = "tutorial-highlight__layer";
        private const float ClipLengthMs = 4000f;
        private const int LayerCount = 4;

        private static readonly CustomStyleProperty<float> InsetLeftProperty;
        private static readonly CustomStyleProperty<float> InsetRightProperty;
        private static readonly CustomStyleProperty<float> InsetTopProperty;
        private static readonly CustomStyleProperty<float> InsetBottomProperty;
        private static readonly string[] LayerClasses;
        private static readonly LayerTracks[] CircleTracks;
        private static readonly LayerTracks[] QuadTracks;
        private static readonly LayerTracks[] ArrowTracks;

        private readonly VisualElement[] _layers;
        private readonly LayerTracks[] _tracks;
        private IVisualElementScheduledItem _tick;
        private VisualElement _target;
        private float _elapsedMs;
        private Rect _appliedRect;
        private bool _isTargetVisible;

        // PORTED_RVA: 0x4d4d2c8
        private static Rect InvalidRect => new Rect(float.NaN, float.NaN, float.NaN, float.NaN);

        // PORTED_RVA: 0x4d4e7dc
        static TutorialHighlightElement()
        {
            InsetLeftProperty = new CustomStyleProperty<float>("--tutorial-highlight-inset-left");
            InsetRightProperty = new CustomStyleProperty<float>("--tutorial-highlight-inset-right");
            InsetTopProperty = new CustomStyleProperty<float>("--tutorial-highlight-inset-top");
            InsetBottomProperty = new CustomStyleProperty<float>("--tutorial-highlight-inset-bottom");

            LayerClasses = new[]
            {
                "tutorial-highlight__gradient",
                "tutorial-highlight__border",
                "tutorial-highlight__line",
                "tutorial-highlight__line-alt"
            };

            float[] commonAlpha = new[]
            {
                0f, 0f,
                0.5f, 0.8f,
                1f, 0.8f,
                2f, 1f,
                3f, 0.8f,
                3.5f, 0.8f,
                4f, 0f
            };

            float[] secondaryAlpha = new[]
            {
                0f, 0f,
                0.5f, 0.6f,
                1f, 0.6f,
                1.0833334f, 0.8f,
                3f, 0.6f,
                3.5f, 0.6f,
                4f, 0f
            };

            float[] rectLinePrimaryScale = new[]
            {
                0f, 2.8f,
                1f, 1f,
                2.8333333f, 2.8f,
                3.8333333f, 1f
            };

            float[] rectLinePrimaryAlpha = new[]
            {
                0f, 0f,
                0.5f, 0.6f,
                1f, 0.6f,
                1.0833334f, 0f,
                2.8333333f, 0f,
                3.3333333f, 0.6f,
                3.8333333f, 0.6f,
                3.9166667f, 0f
            };

            float[] rectLineAltScale = new[]
            {
                0f, 2f,
                1f, 1f,
                2.8333333f, 2f,
                3.8333333f, 1f
            };

            float[] rectLineAltAlpha = new[]
            {
                0f, 0f,
                0.5f, 0.3f,
                1f, 0.3f,
                1.0833334f, 0f,
                2.8333333f, 0f,
                3.3333333f, 0.3f,
                3.8333333f, 0.3f,
                3.9166667f, 0f
            };

            CircleTracks = new[]
            {
                new LayerTracks(
                    Keys(0f, 1.4f, 1f, 1.08f, 2f, 1.12f, 3f, 1.08f, 4f, 1.12f),
                    Keys(commonAlpha)),
                new LayerTracks(
                    Keys(0f, 1.4f, 1f, 1f),
                    Keys(secondaryAlpha)),
                new LayerTracks(
                    Keys(0f, 2f, 1f, 1f, 2.6666667f, 2f, 3.6666667f, 1f),
                    Keys(0f, 0f, 0.5f, 0.6f, 1f, 0.6f, 1.0833334f, 0f, 2.6666667f, 0f, 3.1666667f, 0.6f, 3.6666667f, 0.6f, 3.75f, 0f)),
                new LayerTracks(
                    Keys(0f, 1.6f, 1f, 1f, 2.6666667f, 1.6f, 3.6666667f, 1f),
                    Keys(0f, 0f, 0.5f, 0.3f, 1f, 0.3f, 1.0833334f, 0f, 2.6666667f, 0f, 3.1666667f, 0.3f, 3.6666667f, 0.3f, 3.75f, 0f))
            };

            QuadTracks = new[]
            {
                new LayerTracks(
                    Keys(0f, 1.2f, 1f, 1f, 2f, 1.04f, 3f, 1f, 4f, 1.04f),
                    Keys(commonAlpha)),
                new LayerTracks(
                    Keys(1f, 1f),
                    Keys(0.9166667f, 0f, 1f, 0.6f, 1.0833334f, 0.8f, 3f, 0.6f, 3.5f, 0.6f, 4f, 0f)),
                new LayerTracks(
                    Keys(rectLinePrimaryScale),
                    Keys(rectLinePrimaryAlpha)),
                new LayerTracks(
                    Keys(rectLineAltScale),
                    Keys(rectLineAltAlpha))
            };

            ArrowTracks = new[]
            {
                new LayerTracks(
                    Keys(0f, 1.1f, 1f, 0.9f, 2f, 0.94f, 3f, 0.9f, 4f, 0.92f),
                    Keys(commonAlpha)),
                new LayerTracks(
                    Keys(0f, 1.16f, 1f, 0.98f),
                    Keys(secondaryAlpha)),
                new LayerTracks(
                    Keys(rectLinePrimaryScale),
                    Keys(rectLinePrimaryAlpha)),
                new LayerTracks(
                    Keys(rectLineAltScale),
                    Keys(rectLineAltAlpha))
            };
        }

        // PORTED_RVA: 0x4d4d018
        public TutorialHighlightElement(UIHighlightType highlightType)
        {
            _layers = new VisualElement[LayerCount];
            _appliedRect = InvalidRect;
            _isTargetVisible = true;
            _tracks = GetTracks(highlightType);
            pickingMode = PickingMode.Ignore;
            AddToClassList(RootClass);

            string[] shapeClasses = GetShapeClasses(highlightType);
            for (int i = 0; i < shapeClasses.Length; i++)
            {
                AddToClassList(shapeClasses[i]);
            }

            for (int i = 0; i < LayerCount; i++)
            {
                HighlightLayer layer = new HighlightLayer();
                layer.pickingMode = PickingMode.Ignore;
                layer.AddToClassList(LayerClass);
                layer.AddToClassList(LayerClasses[i]);
                Add(layer);
                _layers[i] = layer;
            }
        }

        // PORTED_RVA: 0x4d4d654
        public void Attach(VisualElement host, VisualElement target)
        {
            if (host == null || target == null)
            {
                return;
            }

            _target = target;
            _elapsedMs = 0f;
            _appliedRect = InvalidRect;
            host.Add(this);
            if (_tick == null)
            {
                _tick = schedule.Execute(OnTick).Every(0L);
            }

            _tick.Resume();
        }

        // PORTED_RVA: 0x4d4d8d0
        public void Detach()
        {
            _tick?.Pause();
            _target = null;
            parent?.Remove(this);
        }

        // PORTED_RVA: 0x4d4d98c
        private static Track Keys(params float[] timeValuePairs)
        {
            Vector2[] keys = new Vector2[timeValuePairs.Length / 2];
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i] = new Vector2(timeValuePairs[i * 2], timeValuePairs[i * 2 + 1]);
            }

            return new Track(keys);
        }

        // PORTED_RVA: 0x4d4d2e0
        private static LayerTracks[] GetTracks(UIHighlightType highlightType)
        {
            if (highlightType == UIHighlightType.Square)
            {
                return QuadTracks;
            }

            return highlightType == UIHighlightType.Circle ? CircleTracks : ArrowTracks;
        }

        // PORTED_RVA: 0x4d4d37c
        private static string[] GetShapeClasses(UIHighlightType highlightType)
        {
            if (highlightType == UIHighlightType.ArrowLeft)
            {
                return new[] { "tutorial-highlight--arrow" };
            }

            if (highlightType == UIHighlightType.Square)
            {
                return new[] { "tutorial-highlight--quad" };
            }

            if (highlightType == UIHighlightType.Circle)
            {
                return new[] { "tutorial-highlight--circle" };
            }

            return new[] { "tutorial-highlight--arrow", "tutorial-highlight--arrow-right" };
        }

        // PORTED_RVA: 0x4d4da80
        private static bool IsUsableRect(Rect rect)
        {
            return float.IsFinite(rect.x)
                && float.IsFinite(rect.y)
                && float.IsFinite(rect.width)
                && float.IsFinite(rect.height)
                && rect.width > 0f
                && rect.height > 0f;
        }

        // PORTED_RVA: 0x4d4dba4
        private void OnTick(TimerState state)
        {
            if (_target == null)
            {
                _tick?.Pause();
                return;
            }

            if (SyncToTarget())
            {
                ApplyFrame(state.deltaTime);
            }
        }

        // PORTED_RVA: 0x4d4dc90
        private bool SyncToTarget()
        {
            VisualElement host = parent;
            if (host == null)
            {
                return false;
            }

            Rect worldRect = _target.panel == null ? InvalidRect : GetTargetWorldRect();
            if (!IsUsableRect(worldRect))
            {
                SetTargetVisible(false);
                return false;
            }

            SetTargetVisible(true);
            Rect localRect = host.WorldToLocal(worldRect);
            if (!IsUsableRect(localRect))
            {
                return true;
            }

            if (_appliedRect == localRect)
            {
                return true;
            }

            _appliedRect = localRect;
            style.left = localRect.x;
            style.top = localRect.y;
            style.width = localRect.width;
            style.height = localRect.height;
            return true;
        }

        // PORTED_RVA: 0x4d4e32c
        private Rect GetTargetWorldRect()
        {
            Rect layoutRect = _target.layout;
            ICustomStyle customStyle = _target.customStyle;
            customStyle.TryGetValue(InsetLeftProperty, out float insetLeft);
            customStyle.TryGetValue(InsetRightProperty, out float insetRight);
            customStyle.TryGetValue(InsetTopProperty, out float insetTop);
            customStyle.TryGetValue(InsetBottomProperty, out float insetBottom);
            Rect localRect = new Rect(
                insetLeft,
                insetTop,
                layoutRect.width - insetRight - insetLeft,
                layoutRect.height - insetBottom - insetTop);
            return _target.LocalToWorld(localRect);
        }

        // PORTED_RVA: 0x4d4e5dc
        private void SetTargetVisible(bool isVisible)
        {
            if (_isTargetVisible == isVisible)
            {
                return;
            }

            _isTargetVisible = isVisible;
            style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // PORTED_RVA: 0x4d4e0c0
        private void ApplyFrame(float deltaMs)
        {
            float next = _elapsedMs + deltaMs;
            float wrapped = next % ClipLengthMs;
            if (next >= ClipLengthMs)
            {
                next = wrapped;
            }

            _elapsedMs = next;
            float timeSeconds = next / 1000f;
            for (int i = 0; i < LayerCount; i++)
            {
                float scale = _tracks[i].Scale.Evaluate(timeSeconds);
                _layers[i].style.scale = new Scale(new Vector2(scale, scale));
                _layers[i].style.opacity = _tracks[i].Alpha.Evaluate(timeSeconds);
            }
        }
    }
}
