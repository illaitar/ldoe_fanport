// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadShortcutGraphic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasRenderer))]
    public sealed class GamepadShortcutGraphic : global::UnityEngine.UI.MaskableGraphic
    {
        private const int CircleSegments = 32;
        private static readonly global::UnityEngine.Vector2[] CirclePoints;
        private static readonly global::UnityEngine.Vector2[] DpadDirections;
        private string _control;
        private bool _playStation;
        private global::UnityEngine.UI.Text _label;
        private global::Assets.Core.Game.Battle.InputModule.GamepadSettings _settings;

        // PORTED_RVA: 0x4aa37f4
        static GamepadShortcutGraphic()
        {
            CirclePoints = CreateCirclePoints();
            DpadDirections = new global::UnityEngine.Vector2[]
            {
                global::UnityEngine.Vector2.up,
                global::UnityEngine.Vector2.right,
                global::UnityEngine.Vector2.down,
                global::UnityEngine.Vector2.left
            };
        }

        // PORTED_RVA: 0x4aa23e4
        public void SetControl(string control, bool playStation, global::Assets.Core.Game.Battle.InputModule.GamepadSettings settings)
        {
            if (_label != null && _control == control && _playStation == playStation && _settings == settings)
            {
                return;
            }

            _settings = settings;
            _control = control;
            _playStation = playStation;
            raycastTarget = false;

            if (_label == null)
            {
                var go = new global::UnityEngine.GameObject(
                    "Label",
                    typeof(global::UnityEngine.RectTransform),
                    typeof(global::UnityEngine.UI.Text));
                go.transform.SetParent(transform, false);
                var rt = (global::UnityEngine.RectTransform)go.transform;
                rt.anchorMin = global::UnityEngine.Vector2.zero;
                rt.anchorMax = global::UnityEngine.Vector2.one;
                rt.offsetMax = global::UnityEngine.Vector2.zero;
                rt.offsetMin = global::UnityEngine.Vector2.zero;
                _label = go.GetComponent<global::UnityEngine.UI.Text>();
                _label.font = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Font>("LegacyRuntime.ttf");
                _label.fontStyle = global::UnityEngine.FontStyle.Bold;
                _label.resizeTextForBestFit = true;
                _label.alignment = global::UnityEngine.TextAnchor.MiddleCenter;
                _label.raycastTarget = false;
            }

            _label.fontSize = settings.ShortcutFontSize;
            _label.resizeTextMinSize = settings.ShortcutMinFontSize;
            _label.resizeTextMaxSize = settings.ShortcutFontSize;
            _label.color = settings.ShortcutLabelColor;
            RefreshLabel();
            SetVerticesDirty();
        }

        // PORTED_RVA: 0x4aa29f4
        protected override void OnEnable()
        {
            base.OnEnable();
            global::I2.Loc.LocalizationManager.OnLocalizeEvent += RefreshLabel;
            RefreshLabel();
        }

        // PORTED_RVA: 0x4aa2aac
        protected override void OnDisable()
        {
            global::I2.Loc.LocalizationManager.OnLocalizeEvent -= RefreshLabel;
            base.OnDisable();
        }

        // PORTED_RVA: 0x4aa2924
        private void RefreshLabel()
        {
            if (_label != null && _settings != null)
            {
                _label.text = _settings.GetButtonLabel(_control, _playStation);
            }
        }

        // PORTED_RVA: 0x4aa2b5c
        protected override void OnPopulateMesh(global::UnityEngine.UI.VertexHelper vh)
        {
            vh.Clear();
            if (_settings == null)
            {
                return;
            }

            global::UnityEngine.Rect rect = GetPixelAdjustedRect();
            global::UnityEngine.Vector2 center = rect.center;
            float radius = global::UnityEngine.Mathf.Min(rect.width, rect.height) * 0.48f;
            global::UnityEngine.Color32 fg = _settings.ShortcutForeground;
            global::UnityEngine.Color32 bg = _settings.ShortcutBackground;

            Circle(vh, center, radius, fg);
            Circle(vh, center, radius - _settings.ShortcutBorderWidth, bg);

            if (_control != null && _control.StartsWith("dpad/"))
            {
                for (int i = 0; i < DpadDirections.Length; i++)
                {
                    global::UnityEngine.Vector2 dir = DpadDirections[i];
                    bool active = (_control == "dpad/up" && dir == global::UnityEngine.Vector2.up) ||
                                  (_control == "dpad/right" && dir == global::UnityEngine.Vector2.right) ||
                                  (_control == "dpad/down" && dir == global::UnityEngine.Vector2.down) ||
                                  (_control == "dpad/left" && dir == global::UnityEngine.Vector2.left);
                    global::UnityEngine.Color32 col = active ? fg : (global::UnityEngine.Color32)_settings.ShortcutInactiveDirection;
                    global::UnityEngine.Vector2 scaled = dir * radius;
                    global::UnityEngine.Vector2 perp = new global::UnityEngine.Vector2(-scaled.y, scaled.x);
                    global::UnityEngine.Vector2 tip = center + scaled * 0.78f;
                    global::UnityEngine.Vector2 baseCenter = center + scaled * 0.2f;
                    Triangle(vh, tip, baseCenter + perp * 0.3f, baseCenter - perp * 0.3f, col);
                }

                return;
            }

            if (!_playStation)
            {
                return;
            }

            float s = radius * 0.48f;
            if (_control == "buttonSouth")
            {
                Line(vh, new global::UnityEngine.Vector2(center.x - s, center.y - s), new global::UnityEngine.Vector2(center.x + s, center.y + s), fg);
                Line(vh, new global::UnityEngine.Vector2(center.x - s, center.y + s), new global::UnityEngine.Vector2(center.x + s, center.y - s), fg);
            }
            else if (_control == "buttonEast")
            {
                Circle(vh, center, s, fg);
                Circle(vh, center, s - _settings.ShortcutSymbolWidth, bg);
            }
            else if (_control == "buttonWest")
            {
                var bl = new global::UnityEngine.Vector2(center.x - s, center.y - s);
                var br = new global::UnityEngine.Vector2(center.x + s, center.y - s);
                var tr = new global::UnityEngine.Vector2(center.x + s, center.y + s);
                var tl = new global::UnityEngine.Vector2(center.x - s, center.y + s);
                Line(vh, bl, br, fg);
                Line(vh, br, tr, fg);
                Line(vh, tr, tl, fg);
                Line(vh, tl, bl, fg);
            }
            else if (_control == "buttonNorth")
            {
                var top = new global::UnityEngine.Vector2(center.x, center.y + s);
                var br = new global::UnityEngine.Vector2(center.x + s, center.y - s);
                var bl = new global::UnityEngine.Vector2(center.x - s, center.y - s);
                Line(vh, top, br, fg);
                Line(vh, br, bl, fg);
                Line(vh, bl, top, fg);
            }
        }

        // PORTED_RVA: 0x4aa3714
        private static global::UnityEngine.Vector2[] CreateCirclePoints()
        {
            var points = new global::UnityEngine.Vector2[CircleSegments];
            for (int i = 0; i < points.Length; i++)
            {
                float a = i * global::UnityEngine.Mathf.PI * 2f / CircleSegments;
                points[i] = new global::UnityEngine.Vector2(global::UnityEngine.Mathf.Cos(a), global::UnityEngine.Mathf.Sin(a));
            }

            return points;
        }

        // PORTED_RVA: 0x4aa32ac
        private static void Circle(global::UnityEngine.UI.VertexHelper vh, global::UnityEngine.Vector2 center, float radius, global::UnityEngine.Color32 color)
        {
            int start = vh.currentVertCount;
            vh.AddVert(center, color, global::UnityEngine.Vector2.zero);
            for (int i = 0; i < CirclePoints.Length; i++)
            {
                vh.AddVert(center + CirclePoints[i] * radius, color, global::UnityEngine.Vector2.zero);
            }

            for (int i = 1; i <= CircleSegments; i++)
            {
                vh.AddTriangle(start, start + i, start + (i % CircleSegments) + 1);
            }
        }

        // PORTED_RVA: 0x4aa35e4
        private void Line(global::UnityEngine.UI.VertexHelper vh, global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Color32 color)
        {
            global::UnityEngine.Vector2 perp = new global::UnityEngine.Vector2(-(b.y - a.y), b.x - a.x).normalized * (_settings.ShortcutSymbolWidth * 0.5f);
            Triangle(vh, a - perp, a + perp, b + perp, color);
            Triangle(vh, a - perp, b + perp, b - perp, color);
        }

        // PORTED_RVA: 0x4aa3478
        private static void Triangle(global::UnityEngine.UI.VertexHelper vh, global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 c, global::UnityEngine.Color32 color)
        {
            int i = vh.currentVertCount;
            vh.AddVert(a, color, global::UnityEngine.Vector2.zero);
            vh.AddVert(b, color, global::UnityEngine.Vector2.zero);
            vh.AddVert(c, color, global::UnityEngine.Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
        }

        // PORTED_RVA: 0x4aa37ec
        public GamepadShortcutGraphic()
        {
        }
    }
}
