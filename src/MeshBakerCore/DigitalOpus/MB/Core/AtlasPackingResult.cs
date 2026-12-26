// PORTED_CLASS: DigitalOpus.MB.Core.AtlasPackingResult
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class AtlasPackingResult
    {
        public int atlasX;
        public int atlasY;
        public int usedW;
        public int usedH;
        public Rect[] rects;
        public AtlasPadding[] padding;
        public int[] srcImgIdxs;
        public object data;

        // PORTED_RVA: 0x8d1ba7c
        public AtlasPackingResult(AtlasPadding[] pds)
        {
            padding = pds;
        }

        // PORTED_RVA: 0x8d1baac
        public void CalcUsedWidthAndHeight()
        {
            float maxX = 0f;
            float maxY = 0f;
            float padX = 0f;
            float padY = 0f;
            for (int i = 0; i < rects.Length; i++)
            {
                padX += padding[i].leftRight * 2f;
                padY += padding[i].topBottom * 2f;
                maxX = Mathf.Max(maxX, rects[i].x + rects[i].width);
                maxY = Mathf.Max(maxY, rects[i].y + rects[i].height);
            }
            usedW = Mathf.CeilToInt(maxX * atlasX + padX);
            usedH = Mathf.CeilToInt(maxY * atlasY + padY);
            if (usedW > atlasX) usedW = atlasX;
            if (usedH > atlasY) usedH = atlasY;
        }

        // PORTED_RVA: 0x8d1bcec
        public override string ToString()
        {
            return string.Format("numRects: {0}, atlasX: {1} atlasY: {2} usedW: {3} usedH: {4}", rects.Length, atlasX, atlasY, usedW, usedH);
        }
    }
}
