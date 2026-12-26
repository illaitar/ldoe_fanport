// PORTED_CLASS: Assets.Core.Game.Dialogs.LabelFontFit
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class LabelFontFit : IDeferredCallHandler
    {
        private const float MinSizeDelta = 0.05f;
        private const float BoundsConvergence = 0.051f;
        private const float SizeRounding = 20f;
        private const float OverflowTolerance = 0.0001f;
        private const int MaxIterationCount = 100;
        private const uint NoCharacter = 0U;
        private const uint TagOpen = 60U;
        private const uint TagClose = 62U;
        private const uint LineFeed = 10U;
        private const uint Hyphen = 45U;
        private const uint SoftHyphen = 173U;
        private const uint ZeroWidthSpace = 8203U;
        private const uint NoBreakSpace = 160U;
        private const uint FigureSpace = 8199U;
        private const uint NonBreakingHyphen = 8209U;
        private const uint NarrowNoBreakSpace = 8239U;
        private const uint WordJoiner = 8288U;
        private const float BaselineShiftThreshold = 0.01f;
        private readonly Label _label;
        private readonly DeferredCall _styleResolvedCall;

        // PORTED_RVA: 0x4d3ef3c
        // PORTED_RVA: 0x4d3ef44
        public float MinFontSize { get; private set; }

        // PORTED_RVA: 0x4d3ef4c
        // PORTED_RVA: 0x4d3ef50
        public float MaxFontSize { get; private set; }

        // PORTED_RVA: 0x4d3f2a4
        public LabelFontFit(Label label, float minFontSize, float maxFontSize)
        {
            _label = label;
            MinFontSize = minFontSize;
            MaxFontSize = maxFontSize;
            _styleResolvedCall = new DeferredCall(_label) { Handler = this };
            _label.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        // PORTED_RVA: 0x4d3ef54
        public void SetRange(float minFontSize, float maxFontSize)
        {
            MinFontSize = minFontSize;
            MaxFontSize = maxFontSize;
            Apply();
        }

        // PORTED_RVA: 0x4d3efbc
        public void Apply()
        {
            Rect rect = _label.contentRect;
            if (rect.width <= 0f)
            {
                return;
            }

            FontAsset fontAsset = _label.resolvedStyle.unityFontDefinition.fontAsset;
            if (fontAsset == null)
            {
                _styleResolvedCall.Request();
                return;
            }

            _label.style.fontSize = FindFontSize(fontAsset, rect.width, GetHeightBound(rect.height));
        }

        // PORTED_RVA: 0x4d42a20
        private float GetHeightBound(float contentHeight)
        {
            IResolvedStyle parentStyle = _label.hierarchy.parent.resolvedStyle;
            float? maxHeight = parentStyle.height;
            if (!maxHeight.HasValue || float.IsNaN(maxHeight.Value) || maxHeight.Value <= 0f)
            {
                return contentHeight;
            }

            float available = maxHeight.Value - parentStyle.paddingTop - parentStyle.paddingBottom - parentStyle.borderTopWidth - parentStyle.borderBottomWidth;
            return available < contentHeight ? contentHeight : available;
        }

        // PORTED_RVA: 0x4d42e44
        public void Dispose()
        {
            _styleResolvedCall.Cancel();
            _label.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _label.style.fontSize = StyleKeyword.Null;
        }

        // PORTED_RVA: 0x4d42f9c
        public void OnDeferredCall(DeferredCall call)
        {
            Apply();
        }

        // PORTED_RVA: 0x4d42fa0
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            Apply();
        }

        // PORTED_RVA: 0x4d42cf0
        private float FindFontSize(FontAsset fontAsset, float width, float height)
        {
            float low = MinFontSize;
            float high = MaxFontSize;
            float size = high;
            for (int i = 0; i < MaxIterationCount; i++)
            {
                if (Fits(fontAsset, size, width, height))
                {
                    if (high - low <= BoundsConvergence || size >= MaxFontSize)
                    {
                        return size;
                    }

                    low = size;
                    float step = Mathf.Max((high - size) * 0.5f, MinSizeDelta);
                    size = Round(size + step);
                    if (size >= MaxFontSize)
                    {
                        size = MaxFontSize;
                    }
                }
                else
                {
                    if (size <= MinFontSize)
                    {
                        return size;
                    }

                    high = size;
                    float step = Mathf.Max((size - low) * 0.5f, MinSizeDelta);
                    size = Round(size - step);
                    if (size <= MinFontSize)
                    {
                        size = MinFontSize;
                    }
                }
            }

            return size;
        }

        // PORTED_RVA: 0x4d4361c
        private float Round(float fontSize)
        {
            float scaled = fontSize * SizeRounding + 0.5f;
            return scaled != float.PositiveInfinity ? (int)scaled / SizeRounding : -107374184f;
        }

        // PORTED_RVA: 0x4d42fa4
        private bool Fits(FontAsset fontAsset, float fontSize, float width, float height)
        {
            FaceInfo faceInfo = fontAsset.faceInfo;
            float baseScale = fontSize / faceInfo.pointSize * faceInfo.scale;
            float lineGap = baseScale * (faceInfo.lineHeight - (faceInfo.ascentLine - faceInfo.descentLine));
            WhiteSpace whiteSpace = _label.resolvedStyle.whiteSpace;
            string text = _label.text;
            int index = SkipTags(text, 0);
            if (index >= text.Length)
            {
                return true;
            }

            float prevLineAscent = 0f;
            float accumulatedHeight = 0f;
            float firstLineAscent = 0f;
            float lineAscent = float.NegativeInfinity;
            float lineDescent = float.PositiveInfinity;
            float lineWidth = 0f;
            bool isLineStart = true;
            bool isFirstLine = true;
            bool noBreakYet = true;
            uint prevCodePoint = LineFeed;
            int wrapIndex = 0;
            float wrapFirstLineAscent = 0f;
            float wrapLineAscent = 0f;
            float wrapLineDescent = 0f;
            uint wrapCodePoint = LineFeed;

            while (index < text.Length)
            {
                uint codePoint = ReadCodePoint(text, index);
                int cpLen = CodePointLength(codePoint);
                index = SkipTags(text, index + cpLen);
                uint next = index < text.Length ? ReadCodePoint(text, index) : NoCharacter;

                if (codePoint == LineFeed)
                {
                    if (isLineStart)
                    {
                        lineAscent = baseScale * faceInfo.ascentLine;
                        lineDescent = baseScale * faceInfo.descentLine;
                    }

                    prevLineAscent = lineAscent;
                    accumulatedHeight += lineGap + (lineAscent - lineDescent);
                    lineWidth = 0f;
                    isFirstLine = false;
                    noBreakYet = true;
                    prevCodePoint = LineFeed;
                    lineDescent = float.PositiveInfinity;
                    isLineStart = true;
                    lineAscent = float.NegativeInfinity;
                    continue;
                }

                FontAsset cpFont = FindFont(fontAsset, codePoint);
                FaceInfo cpFace = cpFont.faceInfo;
                float cpScale = fontSize / cpFace.pointSize * cpFace.scale;
                float advance = GetAdvance(cpFont, codePoint);
                bool isSpace = IsWhiteSpace(codePoint);

                if (isLineStart || !isSpace)
                {
                    float cpAscent = cpScale * cpFace.ascentLine;
                    if (lineAscent <= cpAscent)
                    {
                        lineAscent = cpAscent;
                    }

                    float cpDescent = cpScale * cpFace.descentLine;
                    if (cpDescent <= lineDescent)
                    {
                        lineDescent = cpDescent;
                    }

                    if (isFirstLine)
                    {
                        firstLineAscent = lineAscent;
                    }
                }

                if (!isSpace)
                {
                    float baselineShift = accumulatedHeight > 0f ? lineAscent - prevLineAscent : 0f;
                    if (firstLineAscent - (lineDescent - accumulatedHeight) + baselineShift > height + OverflowTolerance)
                    {
                        return false;
                    }

                    if (lineWidth + advance * cpScale > width + OverflowTolerance)
                    {
                        if (whiteSpace == WhiteSpace.NoWrap || noBreakYet)
                        {
                            return false;
                        }

                        uint wrapCp = ReadCodePoint(text, wrapIndex);
                        FontAsset wrapFont = FindFont(fontAsset, wrapCp);
                        FaceInfo wrapFace = wrapFont.faceInfo;
                        float wrapAscent = wrapFace.ascentLine * fontSize / wrapFace.pointSize * wrapFace.scale;
                        float shift = accumulatedHeight > 0f && Mathf.Abs(wrapLineAscent - prevLineAscent) > BaselineShiftThreshold
                            ? wrapLineAscent - prevLineAscent
                            : -0f;

                        accumulatedHeight += shift + lineGap + (wrapAscent - wrapLineDescent);
                        lineWidth = 0f;
                        isFirstLine = false;
                        noBreakYet = true;
                        index = wrapIndex;
                        isLineStart = true;
                        lineDescent = float.PositiveInfinity;
                        lineAscent = float.NegativeInfinity;
                        prevCodePoint = wrapCodePoint;
                        firstLineAscent = wrapFirstLineAscent;
                        continue;
                    }
                }

                lineWidth += advance * cpScale;
                if (EndsWord(codePoint, prevCodePoint, next) || (noBreakYet && PrecedesCjk(codePoint, next)))
                {
                    noBreakYet = noBreakYet && !EndsWord(codePoint, prevCodePoint, next);
                    if (!EndsWord(codePoint, prevCodePoint, next))
                    {
                        noBreakYet = false;
                    }

                    wrapFirstLineAscent = firstLineAscent;
                    wrapCodePoint = codePoint;
                    wrapLineAscent = lineAscent;
                    wrapLineDescent = lineDescent;
                    wrapIndex = index;
                }

                prevCodePoint = codePoint;
                isLineStart = false;
            }

            return true;
        }

        // PORTED_RVA: 0x4d43ac4
        private bool EndsWord(uint codePoint, uint previous, uint next)
        {
            if (IsWhiteSpace(codePoint))
            {
                return !IsNonBreaking(codePoint);
            }

            if (codePoint == Hyphen)
            {
                return !IsWhiteSpace(previous);
            }

            if (codePoint == SoftHyphen || codePoint == ZeroWidthSpace)
            {
                return true;
            }

            if (IsEastAsian(codePoint))
            {
                TMP_Settings.LineBreakingTable rules = TMP_Settings.linebreakingRules;
                if (!rules.leadingCharacters.Contains(codePoint))
                {
                    return next == NoCharacter || !rules.followingCharacters.Contains(next);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4d43c38
        private bool PrecedesCjk(uint codePoint, uint next)
        {
            if (IsEastAsian(codePoint) || !IsCjk(next))
            {
                return false;
            }

            return !TMP_Settings.linebreakingRules.followingCharacters.Contains(next);
        }

        // PORTED_RVA: 0x4d43cfc
        private bool IsNonBreaking(uint codePoint)
        {
            return codePoint == NoBreakSpace
                || codePoint == FigureSpace
                || codePoint == NonBreakingHyphen
                || codePoint == NarrowNoBreakSpace
                || codePoint == WordJoiner;
        }

        // PORTED_RVA: 0x4d43d48
        private bool IsEastAsian(uint codePoint)
        {
            if (IsHangul(codePoint) && !TMP_Settings.useModernHangulLineBreakingRules)
            {
                return true;
            }

            return IsCjk(codePoint);
        }

        // PORTED_RVA: 0x4d43a84
        private bool IsWhiteSpace(uint codePoint)
        {
            return codePoint <= 0xFFFFU && char.IsWhiteSpace((char)codePoint);
        }

        // PORTED_RVA: 0x4d43ee0
        private bool IsHangul(uint c)
        {
            return (c >= 0x1100U && c <= 0x11FFU)
                || (c >= 0x3130U && c <= 0x318FU)
                || (c >= 0xA960U && c <= 0xA97FU)
                || (c >= 0xAC00U && c <= 0xD7AFU)
                || (c >= 0xD7B0U && c <= 0xD7FFU)
                || (c >= 0xFFA0U && c <= 0xFFDCU);
        }

        // PORTED_RVA: 0x4d43e08
        private bool IsCjk(uint c)
        {
            return (c >= 0x2E80U && c <= 0x2FDFU)
                || (c >= 0x2FF0U && c <= 0x2FFFU)
                || (c >= 0x3000U && c <= 0x303FU)
                || (c >= 0x3040U && c <= 0x30FFU)
                || (c >= 0x3100U && c <= 0x312FU)
                || (c >= 0x3190U && c <= 0x319FU)
                || (c >= 0x31A0U && c <= 0x31BFU)
                || (c >= 0x31C0U && c <= 0x31EFU)
                || (c >= 0x31F0U && c <= 0x31FFU)
                || (c >= 0x3400U && c <= 0x4DBFU)
                || (c >= 0x4E00U && c <= 0x9FFFU)
                || (c >= 0xF900U && c <= 0xFAFFU)
                || (c >= 0xFE10U && c <= 0xFE1FU)
                || (c >= 0xFE30U && c <= 0xFE6FU)
                || (c >= 0xFF65U && c <= 0xFF9FU)
                || (c >= 0x16FE0U && c <= 0x16FFFU)
                || (c >= 0x1AFF0U && c <= 0x1B16FU)
                || (c >= 0x20000U && c <= 0x2A6DFU)
                || (c >= 0x2A700U && c <= 0x2EBE0U)
                || (c >= 0x2F800U && c <= 0x2FA1FU)
                || (c >= 0x30000U && c <= 0x3134AU)
                || (c >= 0x31350U && c <= 0x323AFU);
        }

        // PORTED_RVA: 0x4d43654
        private int SkipTags(string text, int index)
        {
            if (!_label.enableRichText)
            {
                return index;
            }

            while (index < text.Length && text[index] == '<')
            {
                int close = text.IndexOf('>', index);
                if (close < 0)
                {
                    return index;
                }

                index = close + 1;
            }

            return index;
        }

        // PORTED_RVA: 0x4d436dc
        private uint ReadCodePoint(string text, int index)
        {
            char c = text[index];
            if (char.IsHighSurrogate(c) && index + 1 < text.Length && char.IsLowSurrogate(text[index + 1]))
            {
                return (uint)char.ConvertToUtf32(c, text[index + 1]);
            }

            return c;
        }

        // PORTED_RVA: 0x4d437fc
        private int CodePointLength(uint codePoint)
        {
            return codePoint > 0xFFFFU ? 2 : 1;
        }

        // PORTED_RVA: 0x4d4380c
        private FontAsset FindFont(FontAsset fontAsset, uint codePoint)
        {
            if (fontAsset.characterLookupTable.ContainsKey(codePoint))
            {
                return fontAsset;
            }

            foreach (FontAsset fallback in fontAsset.fallbackFontAssetTable)
            {
                if (fallback.characterLookupTable.ContainsKey(codePoint))
                {
                    return fallback;
                }
            }

            return fontAsset;
        }

        // PORTED_RVA: 0x4d439c0
        private float GetAdvance(FontAsset fontAsset, uint codePoint)
        {
            if (fontAsset.characterLookupTable.TryGetValue(codePoint, out Character character))
            {
                return character.glyph.metrics.horizontalAdvance;
            }

            return 0f;
        }
    }
}
