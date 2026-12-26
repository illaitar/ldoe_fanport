#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB2_TexturePackerHorizontalVert : MB2_TexturePacker
    {
        public enum TexturePackingOrientation
        {
            horizontal = 0,
            vertical = 1,
        }

        public TexturePackingOrientation packingOrientation;
        public bool stretchImagesToEdges = true;

        // PORTED_RVA: 0x8d20a2c
        public override AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int padding)
        {
            List<AtlasPadding> paddings = new List<AtlasPadding>();
            for (int i = 0; i < imgWidthHeights.Count; i++)
            {
                AtlasPadding p = default;
                if (packingOrientation == TexturePackingOrientation.horizontal)
                {
                    p.leftRight = 0;
                    p.topBottom = 8;
                }
                else
                {
                    p.leftRight = 8;
                    p.topBottom = 0;
                }
                paddings.Add(p);
            }
            return GetRects(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, false);
        }

        // PORTED_RVA: 0x8d20b88
        public override AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas)
        {
            int maxPadX = 0;
            int maxPadY = 0;
            for (int i = 0; i < paddings.Count; i++)
            {
                maxPadX = Mathf.Max(maxPadX, paddings[i].leftRight);
                maxPadY = Mathf.Max(maxPadY, paddings[i].topBottom);
            }
            int minImageSizeX = maxPadX * 2 + 2;
            int minImageSizeY = maxPadY * 2 + 2;
            if (doMultiAtlas)
            {
                if (packingOrientation == TexturePackingOrientation.vertical)
                {
                    return _GetRectsMultiAtlasVertical(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, minImageSizeX, minImageSizeY, minImageSizeX, minImageSizeY);
                }
                return _GetRectsMultiAtlasHorizontal(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, minImageSizeX, minImageSizeY, minImageSizeX, minImageSizeY);
            }
            AtlasPackingResult res = _GetRectsSingleAtlas(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, minImageSizeX, minImageSizeY, minImageSizeX, minImageSizeY, 0);
            if (res == null)
            {
                return null;
            }
            return new AtlasPackingResult[] { res };
        }

        // PORTED_RVA: 0x8d22350
        private AtlasPackingResult _GetRectsSingleAtlas(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, int recursionDepth)
        {
            AtlasPackingResult res = new AtlasPackingResult(paddings.ToArray());
            List<Rect> rects = new List<Rect>();
            int maxW = 0;
            int maxH = 0;
            int totalDim = 0;
            List<Image> images = new List<Image>();
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Packing rects for: " + imgWidthHeights.Count);
            }
            for (int i = 0; i < imgWidthHeights.Count; i++)
            {
                Image im = new Image(i, (int)imgWidthHeights[i].x, (int)imgWidthHeights[i].y, paddings[i], minImageSizeX, minImageSizeY);
                if (packingOrientation == TexturePackingOrientation.vertical)
                {
                    im.h -= paddings[i].topBottom * 2;
                    im.x = totalDim;
                    im.y = 0;
                    rects.Add(new Rect(im.w, im.h, totalDim, 0f));
                    totalDim += im.w;
                    maxH = Mathf.Max(maxH, im.h);
                }
                else
                {
                    im.w -= paddings[i].leftRight * 2;
                    im.x = 0;
                    im.y = totalDim;
                    rects.Add(new Rect(im.w, im.h, 0f, totalDim));
                    totalDim += im.h;
                    maxW = Mathf.Max(maxW, im.w);
                }
                images.Add(im);
            }

            Vector2 rootWH;
            int outW;
            int outH;
            if (packingOrientation == TexturePackingOrientation.vertical)
            {
                rootWH = new Vector2(totalDim, maxH);
                outW = (int)rootWH.x;
                outH = (int)rootWH.y;
                if (atlasMustBePowerOfTwo)
                {
                    outW = Mathf.Min(CeilToNearestPowerOfTwo(outW), maxDimensionX);
                }
                else
                {
                    outW = Mathf.Min(outW, maxDimensionX);
                }
            }
            else
            {
                rootWH = new Vector2(maxW, totalDim);
                outW = (int)rootWH.x;
                outH = (int)rootWH.y;
                if (atlasMustBePowerOfTwo)
                {
                    outH = Mathf.Min(CeilToNearestPowerOfTwo(outH), maxDimensionY);
                }
                else
                {
                    outH = Mathf.Min(outH, maxDimensionY);
                }
            }

            if (ScaleAtlasToFitMaxDim(rootWH, images, maxDimensionX, maxDimensionY, paddings[0], minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY, ref outW, ref outH, out float padX, out float padY, out int newMinSizeX, out int newMinSizeY))
            {
                Debug.Log("Packing failed returning null atlas result");
                return null;
            }

            res = new AtlasPackingResult(paddings.ToArray());
            res.rects = new Rect[images.Count];
            res.srcImgIdxs = new int[images.Count];
            res.atlasX = outW;
            res.atlasY = outH;
            for (int i = 0; i < images.Count; i++)
            {
                Image im = images[i];
                Rect r;
                if (packingOrientation == TexturePackingOrientation.vertical)
                {
                    float h = stretchImagesToEdges ? 1f : (float)im.h / (float)outH;
                    r = new Rect((float)im.x / (float)outW + padX, (float)im.y / (float)outH, (float)im.w / (float)outW - padX * 2f, h);
                }
                else
                {
                    float w = stretchImagesToEdges ? 1f : (float)im.w / (float)outW;
                    r = new Rect((float)im.x / (float)outW, (float)im.y / (float)outH + padY, w, (float)im.h / (float)outH - padY * 2f);
                }
                res.rects[i] = r;
                res.srcImgIdxs[i] = im.imgId;
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Image: " + i + " imgID=" + im.imgId + " x=" + (r.x * outW) + " y=" + (r.y * outH) + " w=" + (r.width * outW) + " h=" + (r.height * outH) + " padding=" + paddings[i] + " outW=" + outW + " outH=" + outH);
                }
            }
            res.CalcUsedWidthAndHeight();
            return res;
        }

        // PORTED_RVA: 0x8d20d68
        private AtlasPackingResult[] _GetRectsMultiAtlasVertical(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY)
        {
            List<AtlasPackingResult> results = new List<AtlasPackingResult>();
            int atlasWidth = 0;
            int atlasHeight = 0;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Packing rects for: " + imgWidthHeights.Count);
            }
            List<Image> remaining = new List<Image>();
            for (int i = 0; i < imgWidthHeights.Count; i++)
            {
                Image im = new Image(i, (int)imgWidthHeights[i].x, (int)imgWidthHeights[i].y, paddings[i], minImageSizeX, minImageSizeY);
                im.h -= paddings[i].topBottom * 2;
                remaining.Add(im);
            }
            remaining.Sort(new ImageWidthComparer());
            List<Image> curAtlasImages = new List<Image>();
            List<Rect> curAtlasRects = new List<Rect>();
            int spaceRemaining = maxDimensionPassedX;
            while (remaining.Count > 0 || curAtlasImages.Count > 0)
            {
                Image next = PopLargestThatFits(remaining, spaceRemaining, maxDimensionPassedX, curAtlasImages.Count == 0);
                if (next == null)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("Atlas filled creating a new atlas ");
                    }
                    AtlasPackingResult apr = new AtlasPackingResult(paddings.ToArray());
                    apr.atlasX = atlasWidth;
                    apr.atlasY = atlasHeight;
                    Rect[] rectArr = new Rect[curAtlasImages.Count];
                    int[] idxArr = new int[curAtlasImages.Count];
                    for (int i = 0; i < curAtlasImages.Count; i++)
                    {
                        Rect r = new Rect(curAtlasImages[i].x, curAtlasImages[i].y, curAtlasImages[i].w, stretchImagesToEdges ? atlasHeight : curAtlasImages[i].h);
                        rectArr[i] = r;
                        idxArr[i] = curAtlasImages[i].imgId;
                    }
                    apr.rects = rectArr;
                    apr.srcImgIdxs = idxArr;
                    apr.CalcUsedWidthAndHeight();
                    curAtlasImages.Clear();
                    curAtlasRects.Clear();
                    atlasWidth = 0;
                    atlasHeight = 0;
                    results.Add(apr);
                    spaceRemaining = maxDimensionPassedX;
                }
                else
                {
                    next.x = atlasWidth;
                    next.y = 0;
                    curAtlasImages.Add(next);
                    curAtlasRects.Add(new Rect(atlasWidth, 0f, next.w, next.h));
                    atlasWidth += next.w;
                    atlasHeight = Mathf.Max(atlasHeight, next.h);
                    spaceRemaining = maxDimensionPassedX - atlasWidth;
                }
            }

            for (int i = 0; i < results.Count; i++)
            {
                int outW = results[i].atlasX;
                int outH = Mathf.Min(results[i].atlasY, maxDimensionPassedY);
                if (atlasMustBePowerOfTwo)
                {
                    outW = Mathf.Min(CeilToNearestPowerOfTwo(outW), maxDimensionPassedX);
                }
                else
                {
                    outW = Mathf.Min(outW, maxDimensionPassedX);
                }
                results[i].atlasX = outW;
                ScaleAtlasToFitMaxDim(new Vector2(results[i].atlasX, results[i].atlasY), curAtlasImages, maxDimensionPassedX, maxDimensionPassedY, paddings[0], minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY, ref outW, ref outH, out float padX, out float padY, out int newMinSizeX, out int newMinSizeY);
            }
            for (int i = 0; i < results.Count; i++)
            {
                ConvertToRectsWithoutPaddingAndNormalize01(results[i], paddings[i]);
                results[i].CalcUsedWidthAndHeight();
            }
            return results.ToArray();
        }

        // PORTED_RVA: 0x8d21860
        private AtlasPackingResult[] _GetRectsMultiAtlasHorizontal(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY)
        {
            List<AtlasPackingResult> results = new List<AtlasPackingResult>();
            int atlasWidth = 0;
            int atlasHeight = 0;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Packing rects for: " + imgWidthHeights.Count);
            }
            List<Image> remaining = new List<Image>();
            for (int i = 0; i < imgWidthHeights.Count; i++)
            {
                Image im = new Image(i, (int)imgWidthHeights[i].x, (int)imgWidthHeights[i].y, paddings[i], minImageSizeX, minImageSizeY);
                im.w -= paddings[i].leftRight * 2;
                remaining.Add(im);
            }
            remaining.Sort(new ImageHeightComparer());
            List<Image> curAtlasImages = new List<Image>();
            List<Rect> curAtlasRects = new List<Rect>();
            int spaceRemaining = maxDimensionPassedY;
            while (remaining.Count > 0 || curAtlasImages.Count > 0)
            {
                Image next = PopLargestThatFits(remaining, spaceRemaining, maxDimensionPassedY, curAtlasImages.Count == 0);
                if (next == null)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("Atlas filled creating a new atlas ");
                    }
                    AtlasPackingResult apr = new AtlasPackingResult(paddings.ToArray());
                    apr.atlasX = atlasWidth;
                    apr.atlasY = atlasHeight;
                    Rect[] rectArr = new Rect[curAtlasImages.Count];
                    int[] idxArr = new int[curAtlasImages.Count];
                    for (int i = 0; i < curAtlasImages.Count; i++)
                    {
                        Rect r = new Rect(curAtlasImages[i].x, curAtlasImages[i].y, stretchImagesToEdges ? atlasWidth : curAtlasImages[i].w, curAtlasImages[i].h);
                        rectArr[i] = r;
                        idxArr[i] = curAtlasImages[i].imgId;
                    }
                    apr.rects = rectArr;
                    apr.srcImgIdxs = idxArr;
                    curAtlasImages.Clear();
                    curAtlasRects.Clear();
                    atlasHeight = 0;
                    results.Add(apr);
                    spaceRemaining = maxDimensionPassedY;
                }
                else
                {
                    next.x = 0;
                    next.y = atlasHeight;
                    curAtlasImages.Add(next);
                    curAtlasRects.Add(new Rect(0f, atlasHeight, next.w, next.h));
                    atlasHeight += next.h;
                    atlasWidth = Mathf.Max(atlasWidth, next.w);
                    spaceRemaining = maxDimensionPassedY - atlasHeight;
                }
            }

            for (int i = 0; i < results.Count; i++)
            {
                int outH = results[i].atlasY;
                int outW = Mathf.Min(results[i].atlasX, maxDimensionPassedX);
                if (atlasMustBePowerOfTwo)
                {
                    outH = Mathf.Min(CeilToNearestPowerOfTwo(outH), maxDimensionPassedY);
                }
                else
                {
                    outH = Mathf.Min(outH, maxDimensionPassedY);
                }
                results[i].atlasY = outH;
                ScaleAtlasToFitMaxDim(new Vector2(results[i].atlasX, results[i].atlasY), curAtlasImages, maxDimensionPassedX, maxDimensionPassedY, paddings[0], minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY, ref outW, ref outH, out float padX, out float padY, out int newMinSizeX, out int newMinSizeY);
            }
            for (int i = 0; i < results.Count; i++)
            {
                ConvertToRectsWithoutPaddingAndNormalize01(results[i], paddings[i]);
                results[i].CalcUsedWidthAndHeight();
            }
            return results.ToArray();
        }

        // PORTED_RVA: 0x8d23130
        private Image PopLargestThatFits(List<Image> images, int spaceRemaining, int maxDim, bool emptyAtlas)
        {
            if (images.Count == 0)
            {
                return null;
            }
            int imgDim = (packingOrientation == TexturePackingOrientation.vertical) ? images[0].w : images[0].h;
            if (images.Count > 0 && imgDim >= maxDim)
            {
                if (emptyAtlas)
                {
                    Image first = images[0];
                    images.RemoveAt(0);
                    return first;
                }
                return null;
            }
            int i = 0;
            while (i < images.Count && imgDim >= spaceRemaining)
            {
                i++;
            }
            if (i < images.Count)
            {
                Image img = images[i];
                images.RemoveAt(i);
                return img;
            }
            return null;
        }

        // PORTED_RVA: 0x8d23264
        public MB2_TexturePackerHorizontalVert()
        {
        }
    }
}
