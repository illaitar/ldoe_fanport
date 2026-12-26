// PORTED_CLASS: Assets.Core.Game.UI.ScreenScale.ScreenScalePreset
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.UI.ScreenScale
{
    [CreateAssetMenu(fileName = "uiScale@", menuName = "ScriptableObjects/UI/Screen Scale Preset")]
    public class ScreenScalePreset : ScriptableObject
    {
        [Serializable]
        public struct AspectRatioMatch
        {
            [Tooltip("Long side / short side, as W:H or a number. 16:9 and 9:16 are equivalent. Duplicate ratios use the last entry")]
            public string Name;
            [Range(0f, 1f)]
            public float Value;

            // PORTED_RVA: 0x4807520
            private static bool IsValidAspectRatio(string name)
            {
                return TryParseAspectRatio(name, out _);
            }
        }

        [Serializable]
        public struct HeightScale
        {
            public int Height;
            [Range(0.1f, 4f)]
            public float Scale;
        }

        private const float AspectRatio16x10 = 1.6f;
        private const float AspectRatio16x9 = 1.7777778f;
        private const float MinScale = 0.01f;
        private const string AspectRatioScaleTooltip = "UI size multiplier, > 1 makes UI bigger. Scale With Screen Size: divides Ref Resolution. Constant Pixel Size: multiplies Scale Factor";
        private readonly List<Vector2> _matchPoints = new List<Vector2>();
        private readonly List<Vector2> _heightPoints = new List<Vector2>();
        private bool _pointsReady;
        [SerializeField]
        private bool _scaleWithScreenSize = true;
        [SerializeField]
        [Tooltip("Scale by pixel height. Between points: linear interpolation. Outside the table: proportional to height. Duplicate heights use the last entry")]
        private HeightScale[] _scaleFactor = new HeightScale[]
        {
            new HeightScale { Height = 768, Scale = 1.02f },
            new HeightScale { Height = 900, Scale = 1.2f },
            new HeightScale { Height = 1080, Scale = 1.44f },
            new HeightScale { Height = 1440, Scale = 1.92f },
            new HeightScale { Height = 2160, Scale = 2.88f },
        };
        [SerializeField]
        private Vector2 _refResolution = new Vector2(750f, 1334f);
        [SerializeField]
        [Range(0.1f, 4f)]
        private float _refResolutionScale = 1f;
        [SerializeField]
        private List<AspectRatioMatch> _matchWidthOrHeight = new List<AspectRatioMatch>
        {
            new AspectRatioMatch { Name = "4:3", Value = 0.5f },
            new AspectRatioMatch { Name = "16:10", Value = 0.5f },
            new AspectRatioMatch { Name = "16:9", Value = 0.5f },
        };
        [SerializeField]
        [Tooltip("At this long side / short side ratio and below, Min Aspect Ratio Scale is used")]
        private float _minAspectRatio = AspectRatio16x10;
        [SerializeField]
        [Tooltip("At this long side / short side ratio and above, Max Aspect Ratio Scale is used")]
        private float _maxAspectRatio = AspectRatio16x9;
        [SerializeField]
        [Tooltip(AspectRatioScaleTooltip)]
        private float _minAspectRatioScale = 1f;
        [SerializeField]
        [Tooltip(AspectRatioScaleTooltip)]
        private float _maxAspectRatioScale = 1f;

        // PORTED_RVA: 0x4806274
        public void Apply(CanvasScaler scaler, int screenWidth, int screenHeight)
        {
            if (screenHeight <= 0 || screenWidth <= 0 || scaler == null)
            {
                return;
            }

            PreparePoints();
            float aspectRatio = (float)Math.Max(screenWidth, screenHeight) / Math.Min(screenWidth, screenHeight);
            float aspectRatioScale = GetAspectRatioScale(aspectRatio);
            if (!_scaleWithScreenSize)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                float heightScale = GetHeightScale(screenHeight);
                scaler.scaleFactor = GetPositiveValue((double)aspectRatioScale * heightScale, 1f);
            }
            else
            {
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                float match = Interpolate(_matchPoints, aspectRatio, 0.5f);
                double scale = (double)aspectRatioScale * GetPositiveValue(_refResolutionScale, 1f);
                if (screenWidth < screenHeight)
                {
                    scale /= Math.Pow(aspectRatio, (double)match + match);
                }

                float refWidth = GetPositiveValue(_refResolution.x, 750f);
                float refHeight = GetPositiveValue(_refResolution.y, 1334f);
                scaler.referenceResolution = new Vector2(
                    GetPositiveValue(refWidth / scale, 1f),
                    GetPositiveValue(refHeight / scale, 1f));
                scaler.matchWidthOrHeight = match;
            }

            if (scaler.isActiveAndEnabled)
            {
                scaler.enabled = false;
                scaler.enabled = true;
            }
        }

        // PORTED_RVA: 0x48067d8
        public static float GetAspectRatio(int width, int height)
        {
            int min = Math.Min(width, height);
            if (min < 1)
            {
                return 0f;
            }

            return (float)Math.Max(width, height) / min;
        }

        // PORTED_RVA: 0x4806c44
        public void Apply(PanelSettings panel, int screenWidth, int screenHeight)
        {
            if (panel == null || !_scaleWithScreenSize || screenHeight <= 0 || screenWidth <= 0)
            {
                return;
            }

            if (panel.scaleMode == PanelScaleMode.ScaleWithScreenSize)
            {
                float match = GetMatchWidthOrHeight((float)Math.Max(screenWidth, screenHeight) / Math.Min(screenWidth, screenHeight));
                if (!Mathf.Approximately(panel.match, match))
                {
                    panel.match = match;
                }
            }
        }

        // PORTED_RVA: 0x4806d38
        private float GetMatchWidthOrHeight(float aspectRatio)
        {
            PreparePoints();
            return Interpolate(_matchPoints, aspectRatio, 0.5f);
        }

        // PORTED_RVA: 0x4806808
        private float GetAspectRatioScale(float aspectRatio)
        {
            float minRatio = NormalizeAspectRatio(_minAspectRatio, AspectRatio16x10);
            float maxRatio = NormalizeAspectRatio(_maxAspectRatio, AspectRatio16x9);
            double t = minRatio == maxRatio ? 0.0 : Mathf.Clamp01((aspectRatio - minRatio) / (maxRatio - minRatio));
            float minScale = GetPositiveValue(_minAspectRatioScale, 1f);
            float maxScale = GetPositiveValue(_maxAspectRatioScale, 1f);
            return (float)((1.0 - t) * minScale + t * maxScale);
        }

        // PORTED_RVA: 0x48064c0
        private void PreparePoints()
        {
            if (_pointsReady)
            {
                return;
            }

            _matchPoints.Clear();
            if (_matchWidthOrHeight != null)
            {
                foreach (AspectRatioMatch entry in _matchWidthOrHeight)
                {
                    if (TryParseAspectRatio(entry.Name, out float ratio) && IsFinite(entry.Value))
                    {
                        SetPoint(_matchPoints, ratio, Mathf.Clamp01(entry.Value));
                    }
                }
            }

            _heightPoints.Clear();
            if (_scaleFactor != null)
            {
                for (int i = 0; i < _scaleFactor.Length; i++)
                {
                    HeightScale entry = _scaleFactor[i];
                    if (entry.Height > 0 && entry.Scale > 0f && IsFinite(Mathf.Abs(entry.Scale)))
                    {
                        SetPoint(_heightPoints, entry.Height, GetPositiveValue(entry.Scale, 1f));
                    }
                }
            }

            _matchPoints.Sort(ComparePoints);
            _heightPoints.Sort(ComparePoints);
            _pointsReady = true;
        }

        // PORTED_RVA: 0x4806b3c
        private float GetHeightScale(int screenHeight)
        {
            if (_heightPoints.Count == 0)
            {
                return 1f;
            }

            Vector2 first = _heightPoints[0];
            Vector2 last = _heightPoints[_heightPoints.Count - 1];
            if (screenHeight < first.x)
            {
                return GetPositiveValue((double)screenHeight * first.y / first.x, 1f);
            }

            if (screenHeight > last.x)
            {
                return GetPositiveValue((double)screenHeight * last.y / last.x, 1f);
            }

            return Interpolate(_heightPoints, screenHeight, 1f);
        }

        // PORTED_RVA: 0x4806f64
        private static void SetPoint(List<Vector2> points, float x, float y)
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i].x == x)
                {
                    points[i] = new Vector2(x, y);
                    return;
                }
            }

            points.Add(new Vector2(x, y));
        }

        // PORTED_RVA: 0x48070a8
        private static int ComparePoints(Vector2 a, Vector2 b)
        {
            return a.x.CompareTo(b.x);
        }

        // PORTED_RVA: 0x4806950
        private static float Interpolate(List<Vector2> points, float x, float fallback)
        {
            if (points.Count == 0)
            {
                return fallback;
            }

            if (x <= points[0].x)
            {
                return points[0].y;
            }

            for (int i = 0; i < points.Count - 1; i++)
            {
                if (x <= points[i + 1].x)
                {
                    return InterpolateValue(points[i].y, points[i + 1].y, (x - points[i].x) / (points[i + 1].x - points[i].x));
                }
            }

            return points[points.Count - 1].y;
        }

        // PORTED_RVA: 0x4806db0
        private static float InterpolateValue(float lower, float upper, float t)
        {
            return (float)((1.0 - t) * lower + (double)t * upper);
        }

        // PORTED_RVA: 0x4806dd8
        private static bool TryParseAspectRatio(string name, out float aspectRatio)
        {
            aspectRatio = 0f;
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string[] parts = name.Split(':');
            double rawRatio;
            if (parts.Length == 2)
            {
                if (!TryParseFloat(parts[0], out float width) || !TryParseFloat(parts[1], out float height))
                {
                    return false;
                }

                if (width <= 0f || height <= 0f)
                {
                    return false;
                }

                rawRatio = (double)width / height;
            }
            else if (parts.Length == 1)
            {
                if (!TryParseFloat(parts[0], out float ratio) || ratio <= 0f)
                {
                    return false;
                }

                rawRatio = ratio;
            }
            else
            {
                return false;
            }

            aspectRatio = NormalizeAspectRatio(rawRatio, 0f);
            return aspectRatio > 0f;
        }

        // PORTED_RVA: 0x48070c8
        private static bool TryParseFloat(string value, out float result)
        {
            string normalized = value.Trim().Replace(',', '.');
            return float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && IsFinite(result);
        }

        // PORTED_RVA: 0x4806d64
        private static float NormalizeAspectRatio(double ratio, float fallback)
        {
            if (ratio > 0.0 && !double.IsNaN(ratio) && !double.IsInfinity(ratio))
            {
                double normalized = ratio >= 1.0 ? ratio : 1.0 / ratio;
                if (normalized <= float.MaxValue)
                {
                    return (float)normalized;
                }
            }

            return fallback;
        }

        // PORTED_RVA: 0x4806f50
        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        // PORTED_RVA: 0x4806a98
        private static float GetPositiveValue(double value, float fallback = 1f)
        {
            if (!double.IsNaN(value) && value > 0.0 && !double.IsInfinity(value))
            {
                return (float)Math.Min(Math.Max(value, MinScale), float.MaxValue);
            }

            return fallback;
        }

        // PORTED_RVA: 0x4807188
        internal void InvalidateCache()
        {
            _pointsReady = false;
        }

        // PORTED_RVA: 0x4807190
        private void OnEnable()
        {
            _pointsReady = false;
        }

        // PORTED_RVA: 0x4807198
        public ScreenScalePreset()
        {
        }
    }
}
