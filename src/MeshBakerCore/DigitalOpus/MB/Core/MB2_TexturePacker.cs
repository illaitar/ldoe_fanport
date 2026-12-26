#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public abstract class MB2_TexturePacker
    {
        internal enum NodeType
        {
            Container = 0,
            maxDim = 1,
            regular = 2,
        }

        internal class PixRect
        {
            public int x;
            public int y;
            public int w;
            public int h;

            // PORTED_RVA: 0x8d1c6dc
            public PixRect(int xx, int yy, int ww, int hh)
            {
                x = xx;
                y = yy;
                w = ww;
                h = hh;
            }

            // PORTED_RVA: 0x8d1c71c
            public override string ToString()
            {
                return string.Format("x={0},y={1},w={2},h={3}", x, y, w, h);
            }
        }

        internal class Image
        {
            public int imgId;
            public int w;
            public int h;
            public int x;
            public int y;

            // PORTED_RVA: 0x8d1c8ec
            public Image(int id, int tw, int th, AtlasPadding padding, int minImageSizeX, int minImageSizeY)
            {
                imgId = id;
                w = Mathf.Max(tw + padding.leftRight * 2, minImageSizeX);
                h = Mathf.Max(th + padding.topBottom * 2, minImageSizeY);
            }
        }

        internal class ImgIDComparer : IComparer<Image>
        {
            // PORTED_RVA: 0x8d1c95c
            public int Compare(Image x, Image y)
            {
                if (x.imgId > y.imgId)
                {
                    return 1;
                }
                if (x.imgId == y.imgId)
                {
                    return 0;
                }
                return -1;
            }

            // PORTED_RVA: 0x8d1c988
            public ImgIDComparer()
            {
            }
        }

        internal class ImageHeightComparer : IComparer<Image>
        {
            // PORTED_RVA: 0x8d1c990
            public int Compare(Image x, Image y)
            {
                if (x.h > y.h)
                {
                    return -1;
                }
                if (x.h == y.h)
                {
                    return 0;
                }
                return 1;
            }

            // PORTED_RVA: 0x8d1c9bc
            public ImageHeightComparer()
            {
            }
        }

        internal class ImageWidthComparer : IComparer<Image>
        {
            // PORTED_RVA: 0x8d1c9c4
            public int Compare(Image x, Image y)
            {
                if (x.w > y.w)
                {
                    return -1;
                }
                if (x.w == y.w)
                {
                    return 0;
                }
                return 1;
            }

            // PORTED_RVA: 0x8d1c9f0
            public ImageWidthComparer()
            {
            }
        }

        internal class ImageAreaComparer : IComparer<Image>
        {
            // PORTED_RVA: 0x8d1c9f8
            public int Compare(Image x, Image y)
            {
                int ax = x.w * x.h;
                int ay = y.w * y.h;
                if (ax > ay)
                {
                    return -1;
                }
                if (ax == ay)
                {
                    return 0;
                }
                return 1;
            }

            // PORTED_RVA: 0x8d1ca2c
            public ImageAreaComparer()
            {
            }
        }

        public const int MAX_ATLAS_SIZE = 8192;
        public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
        internal const int MAX_RECURSION_DEPTH = 10;
        public bool atlasMustBePowerOfTwo = true;

        // PORTED_RVA: 0x8d1bf10
        public static int RoundToNearestPositivePowerOfTwo(int x)
        {
            int p = (int)Mathf.Pow(2f, Mathf.RoundToInt(Mathf.Log((float)x) / Mathf.Log(2f)));
            if (p == 0 || p == 1)
            {
                p = 2;
            }
            return p;
        }

        // PORTED_RVA: 0x8d1c028
        public static int CeilToNearestPowerOfTwo(int x)
        {
            int p = (int)Mathf.Pow(2f, Mathf.Ceil(Mathf.Log((float)x) / Mathf.Log(2f)));
            if (p == 0 || p == 1)
            {
                p = 2;
            }
            return p;
        }

        public abstract AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int padding);

        public abstract AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas);

        // PORTED_RVA: 0x8d1c074
        internal bool ScaleAtlasToFitMaxDim(Vector2 rootWH, List<Image> images, int maxDimensionX, int maxDimensionY, AtlasPadding padding, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, ref int outW, ref int outH, out float padX, out float padY, out int newMinSizeX, out int newMinSizeY)
        {
            newMinSizeX = minImageSizeX;
            newMinSizeY = minImageSizeY;
            bool redoPacking = false;
            padX = (float)padding.leftRight / (float)outW;
            if (rootWH.x > (float)maxDimensionX)
            {
                padX = (float)padding.leftRight / (float)maxDimensionX;
                float scaleFactor = (float)maxDimensionX / rootWH.x;
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Packing exceeded atlas width shrinking to " + scaleFactor);
                }
                for (int i = 0; i < images.Count; i++)
                {
                    Image im = images[i];
                    if ((float)im.w * scaleFactor < (float)masterImageSizeX)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("Small images are being scaled to zero. Will need to redo packing with larger minTexSizeX.");
                        }
                        redoPacking = true;
                        newMinSizeX = Mathf.CeilToInt((float)minImageSizeX / scaleFactor);
                    }
                    int right = (int)((float)(im.x + im.w) * scaleFactor);
                    im.x = (int)((float)im.x * scaleFactor);
                    im.w = right - im.x;
                }
                outW = maxDimensionX;
            }
            padY = (float)padding.topBottom / (float)outH;
            if (rootWH.y > (float)maxDimensionY)
            {
                padY = (float)padding.topBottom / (float)maxDimensionY;
                float scaleFactor = (float)maxDimensionY / rootWH.y;
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Packing exceeded atlas height shrinking to " + scaleFactor);
                }
                for (int i = 0; i < images.Count; i++)
                {
                    Image im = images[i];
                    if ((float)im.h * scaleFactor < (float)masterImageSizeY)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("Small images are being scaled to zero. Will need to redo packing with larger minTexSizeY.");
                        }
                        redoPacking = true;
                        newMinSizeY = Mathf.CeilToInt((float)minImageSizeY / scaleFactor);
                    }
                    int bottom = (int)((float)(im.y + im.h) * scaleFactor);
                    im.y = (int)((float)im.y * scaleFactor);
                    im.h = bottom - im.y;
                }
                outH = maxDimensionY;
            }
            return redoPacking;
        }

        // PORTED_RVA: 0x8d1c598
        public void ConvertToRectsWithoutPaddingAndNormalize01(AtlasPackingResult rr, AtlasPadding padding)
        {
            for (int i = 0; i < rr.rects.Length; i++)
            {
                rr.rects[i].x = (rr.rects[i].x + (float)padding.leftRight) / (float)rr.atlasX;
                rr.rects[i].y = (rr.rects[i].y + (float)padding.topBottom) / (float)rr.atlasY;
                rr.rects[i].width = (rr.rects[i].width - (float)(padding.leftRight * 2)) / (float)rr.atlasX;
                rr.rects[i].height = (rr.rects[i].height - (float)(padding.topBottom * 2)) / (float)rr.atlasY;
            }
        }

        // PORTED_RVA: 0x8d1c6c4
        protected MB2_TexturePacker()
        {
        }
    }
}
