#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    internal class MB3_TextureCombinerPackerMeshBakerHorizontalVertical : MB3_TextureCombinerPackerMeshBaker
    {
        private interface IPipeline
        {
            MB2_PackingAlgorithmEnum GetPackingAlg();
            void SortTexSetIntoBins(MB_TexSet texSet, List<MB_TexSet> horizontalVert, List<MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight);
            MB_TextureTilingTreatment GetEdge2EdgeTreatment();
            void InitializeAtlasPadding(ref AtlasPadding padding, int paddingValue);
            void MergeAtlasPackingResultStackBonAInternal(AtlasPackingResult a, AtlasPackingResult b, out Rect AatlasToFinal, out Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, out int atlasX, out int atlasY);
            void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, out int atlasRegularMaxWidth, out int atlasRegularMaxHeight);
        }

        private class VerticalPipeline : IPipeline
        {
            // PORTED_RVA: 0x8d367b8
            public MB2_PackingAlgorithmEnum GetPackingAlg()
            {
                return MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical;
            }

            // PORTED_RVA: 0x8d367c0
            public void SortTexSetIntoBins(MB_TexSet texSet, List<MB_TexSet> horizontalVert, List<MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight)
            {
                if (texSet.idealHeight_pix >= maxAtlasHeight && texSet.ts[0].GetEncapsulatingSamplingRect().height >= 1.0)
                {
                    horizontalVert.Add(texSet);
                }
                else
                {
                    regular.Add(texSet);
                }
            }

            // PORTED_RVA: 0x8d36904
            public MB_TextureTilingTreatment GetEdge2EdgeTreatment()
            {
                return MB_TextureTilingTreatment.edgeToEdgeY;
            }

            // PORTED_RVA: 0x8d3690c
            public void InitializeAtlasPadding(ref AtlasPadding padding, int paddingValue)
            {
                padding.topBottom = 0;
                padding.leftRight = paddingValue;
            }

            // PORTED_RVA: 0x8d36914
            public void MergeAtlasPackingResultStackBonAInternal(AtlasPackingResult a, AtlasPackingResult b, out Rect AatlasToFinal, out Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, out int atlasX, out int atlasY)
            {
                float totalUsedW = (float)(a.usedW + b.usedW);
                float aW;
                float bW;
                if (totalUsedW > (float)maxWidthDim)
                {
                    float scale = (float)maxWidthDim / totalUsedW;
                    aW = (float)Mathf.FloorToInt(scale * (float)a.usedW) / (float)maxWidthDim;
                    bW = 1f - aW;
                }
                else
                {
                    aW = (float)a.usedW / totalUsedW;
                    bW = (float)b.usedW / totalUsedW;
                }
                AatlasToFinal = new Rect(0f, 0f, aW, 1f);
                BatlasToFinal = new Rect(aW, 0f, bW, 1f);
                if (a.atlasX < b.atlasX)
                {
                    AatlasToFinal.width = (float)a.atlasX / (float)b.atlasX;
                }
                else if (b.atlasX < a.atlasX && !stretchBToAtlasWidth)
                {
                    BatlasToFinal.width = (float)b.atlasX / (float)a.atlasX;
                }
                atlasX = a.usedW + b.usedW;
                atlasY = Mathf.Max(a.usedH, b.usedH);
            }

            // PORTED_RVA: 0x8d36b14
            public void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, out int atlasRegularMaxWidth, out int atlasRegularMaxHeight)
            {
                atlasRegularMaxWidth = maxAtlasWidth - usedHorizontalVertWidth;
                atlasRegularMaxHeight = maxAtlasHeight;
            }

            // PORTED_RVA: 0x8d36310
            public VerticalPipeline()
            {
            }
        }

        private class HorizontalPipeline : IPipeline
        {
            // PORTED_RVA: 0x8d36b24
            public MB2_PackingAlgorithmEnum GetPackingAlg()
            {
                return MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal;
            }

            // PORTED_RVA: 0x8d36b2c
            public void SortTexSetIntoBins(MB_TexSet texSet, List<MB_TexSet> horizontalVert, List<MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight)
            {
                if (texSet.idealWidth_pix >= maxAtlasWidth && texSet.ts[0].GetEncapsulatingSamplingRect().width >= 1.0)
                {
                    horizontalVert.Add(texSet);
                }
                else
                {
                    regular.Add(texSet);
                }
            }

            // PORTED_RVA: 0x8d36c70
            public MB_TextureTilingTreatment GetEdge2EdgeTreatment()
            {
                return MB_TextureTilingTreatment.edgeToEdgeX;
            }

            // PORTED_RVA: 0x8d36c78
            public void InitializeAtlasPadding(ref AtlasPadding padding, int paddingValue)
            {
                padding.topBottom = paddingValue;
                padding.leftRight = 0;
            }

            // PORTED_RVA: 0x8d36c80
            public void MergeAtlasPackingResultStackBonAInternal(AtlasPackingResult a, AtlasPackingResult b, out Rect AatlasToFinal, out Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, out int atlasX, out int atlasY)
            {
                float totalUsedH = (float)(a.usedH + b.usedH);
                float aH;
                float bH;
                if (totalUsedH > (float)maxHeightDim)
                {
                    float scale = (float)maxHeightDim / totalUsedH;
                    aH = (float)Mathf.FloorToInt(scale * (float)a.usedH) / (float)maxHeightDim;
                    bH = 1f - aH;
                }
                else
                {
                    aH = (float)a.usedH / totalUsedH;
                    bH = (float)b.usedH / totalUsedH;
                }
                AatlasToFinal = new Rect(0f, 0f, 1f, aH);
                BatlasToFinal = new Rect(0f, aH, 1f, bH);
                if (a.atlasX < b.atlasX)
                {
                    AatlasToFinal.width = (float)a.atlasX / (float)b.atlasX;
                }
                else if (b.atlasX < a.atlasX && !stretchBToAtlasWidth)
                {
                    BatlasToFinal.width = (float)b.atlasX / (float)a.atlasX;
                }
                atlasX = Mathf.Max(a.usedW, b.usedW);
                atlasY = a.usedH + b.usedH;
            }

            // PORTED_RVA: 0x8d36e80
            public void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, out int atlasRegularMaxWidth, out int atlasRegularMaxHeight)
            {
                atlasRegularMaxWidth = maxAtlasWidth;
                atlasRegularMaxHeight = maxAtlasHeight - usedHorizontalVertHeight;
            }

            // PORTED_RVA: 0x8d36e90
            public HorizontalPipeline()
            {
            }
        }

        public enum AtlasDirection
        {
            horizontal = 0,
            vertical = 1,
        }

        private AtlasDirection _atlasDirection;

        // PORTED_RVA: 0x8d350ac
        public MB3_TextureCombinerPackerMeshBakerHorizontalVertical(AtlasDirection ad)
        {
            _atlasDirection = ad;
        }

        // PORTED_RVA: 0x8d350d4
        public override AtlasPackingResult[] CalculateAtlasRectangles(MB3_TextureCombinerPipeline.TexturePipelineData data, bool doMultiAtlas, MB2_LogLevel LOG_LEVEL)
        {
            IPipeline pipeline;
            if (_atlasDirection == AtlasDirection.horizontal)
            {
                pipeline = new HorizontalPipeline();
            }
            else
            {
                pipeline = new VerticalPipeline();
            }

            if (_atlasDirection == AtlasDirection.horizontal)
            {
                if (!data._useMaxAtlasWidthOverride)
                {
                    int maxW = 2;
                    for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
                    {
                        MB_TexSet ts = data.distinctMaterialTextures[i];
                        int w;
                        if (data._fixOutOfBoundsUVs)
                        {
                            w = (int)ts.GetMaxRawTextureHeightWidth().x;
                        }
                        else
                        {
                            w = ts.idealWidth_pix;
                        }
                        if (ts.idealWidth_pix > maxW)
                        {
                            maxW = w;
                        }
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("Calculated max atlas width: " + maxW);
                    }
                    data._maxAtlasWidth = maxW;
                }
            }
            else if (!data._useMaxAtlasHeightOverride)
            {
                int maxH = 2;
                for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
                {
                    MB_TexSet ts = data.distinctMaterialTextures[i];
                    int h;
                    if (data._fixOutOfBoundsUVs)
                    {
                        h = (int)ts.GetMaxRawTextureHeightWidth().y;
                    }
                    else
                    {
                        h = ts.idealHeight_pix;
                    }
                    if (ts.idealHeight_pix > maxH)
                    {
                        maxH = h;
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Calculated max atlas height: " + maxH);
                }
                data._maxAtlasHeight = maxH;
            }

            List<MB_TexSet> horizontalVert = new List<MB_TexSet>();
            List<MB_TexSet> regular = new List<MB_TexSet>();
            for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
            {
                pipeline.SortTexSetIntoBins(data.distinctMaterialTextures[i], horizontalVert, regular, data._maxAtlasWidth, data._maxAtlasHeight);
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("Splitting list of distinctMaterialTextures numHorizontalVertical={0} numRegular={1} maxAtlasWidth={2} maxAtlasHeight={3}", horizontalVert.Count, regular.Count, data._maxAtlasWidth, data._maxAtlasHeight));
            }

            AtlasPackingResult[] aprHV;
            if (horizontalVert.Count > 0)
            {
                MB2_PackingAlgorithmEnum alg = pipeline.GetPackingAlg();
                List<Vector2> imgWidthHeights = new List<Vector2>();
                for (int i = 0; i < horizontalVert.Count; i++)
                {
                    horizontalVert[i].SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(pipeline.GetEdge2EdgeTreatment());
                    imgWidthHeights.Add(new Vector2(horizontalVert[i].idealWidth_pix, horizontalVert[i].idealHeight_pix));
                }
                MB2_TexturePacker tp = MB3_TextureCombinerPipeline.CreateTexturePacker(alg);
                tp.atlasMustBePowerOfTwo = false;
                List<AtlasPadding> paddings = new List<AtlasPadding>();
                for (int i = 0; i < imgWidthHeights.Count; i++)
                {
                    AtlasPadding p = default;
                    pipeline.InitializeAtlasPadding(ref p, data._atlasPadding_pix);
                    paddings.Add(p);
                }
                tp.LOG_LEVEL = MB2_LogLevel.trace;
                aprHV = tp.GetRects(imgWidthHeights, paddings, data._maxAtlasWidth, data._maxAtlasHeight, false);
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("Packed {0} textures with edgeToEdge tiling into an atlas of size {1} by {2} usedW {3} usedH {4}", horizontalVert.Count, aprHV[0].atlasX, aprHV[0].atlasY, aprHV[0].usedW, aprHV[0].usedH));
                }
            }
            else
            {
                aprHV = new AtlasPackingResult[0];
            }

            AtlasPackingResult[] aprReg;
            if (regular.Count > 0)
            {
                List<Vector2> imgWidthHeights = new List<Vector2>();
                for (int i = 0; i < regular.Count; i++)
                {
                    imgWidthHeights.Add(new Vector2(regular[i].idealWidth_pix, regular[i].idealHeight_pix));
                }
                MB2_TexturePacker tp = MB3_TextureCombinerPipeline.CreateTexturePacker(MB2_PackingAlgorithmEnum.MeshBakerTexturePacker);
                tp.atlasMustBePowerOfTwo = false;
                List<AtlasPadding> paddings = new List<AtlasPadding>();
                for (int i = 0; i < imgWidthHeights.Count; i++)
                {
                    AtlasPadding p = default;
                    p.topBottom = data._atlasPadding_pix;
                    p.leftRight = data._atlasPadding_pix;
                    paddings.Add(p);
                }
                int usedHVW = 0;
                int usedHVH = 0;
                if (aprHV.Length != 0)
                {
                    usedHVW = aprHV[0].atlasX;
                    usedHVH = aprHV[0].atlasY;
                }
                pipeline.GetExtraRoomForRegularAtlas(usedHVW, usedHVH, data._maxAtlasWidth, data._maxAtlasHeight, out int regMaxW, out int regMaxH);
                aprReg = tp.GetRects(imgWidthHeights, paddings, regMaxW, regMaxH, false);
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log(string.Format("Packed {0} textures without edgeToEdge tiling into an atlas of size {1} by {2} usedW {3} usedH {4}", regular.Count, aprReg[0].atlasX, aprReg[0].atlasY, aprReg[0].usedW, aprReg[0].usedH));
                }
            }
            else
            {
                aprReg = new AtlasPackingResult[0];
            }

            AtlasPackingResult merged;
            if (aprHV.Length == 0 && aprReg.Length == 0)
            {
                return null;
            }
            if (aprHV.Length > 0 && aprReg.Length > 0)
            {
                merged = MergeAtlasPackingResultStackBonA(aprHV[0], aprReg[0], data._maxAtlasWidth, data._maxAtlasHeight, true, pipeline);
            }
            else if (aprHV.Length > 0)
            {
                merged = aprHV[0];
            }
            else
            {
                merged = aprReg[0];
            }

            horizontalVert.AddRange(regular);
            data.distinctMaterialTextures = horizontalVert;
            if (merged != null)
            {
                return new AtlasPackingResult[] { merged };
            }
            return new AtlasPackingResult[0];
        }

        // PORTED_RVA: 0x8d36318
        private static AtlasPackingResult MergeAtlasPackingResultStackBonA(AtlasPackingResult a, AtlasPackingResult b, int maxWidthDim, int maxHeightDim, bool stretchBToAtlasWidth, IPipeline pipeline)
        {
            pipeline.MergeAtlasPackingResultStackBonAInternal(a, b, out Rect AatlasToFinal, out Rect BatlasToFinal, stretchBToAtlasWidth, maxWidthDim, maxHeightDim, out int atlasX, out int atlasY);
            Rect[] rects = new Rect[a.rects.Length + b.rects.Length];
            AtlasPadding[] paddings = new AtlasPadding[a.rects.Length + b.rects.Length];
            int[] srcImgIdxs = new int[a.rects.Length + b.rects.Length];
            Array.Copy(a.padding, paddings, a.padding.Length);
            Array.Copy(b.padding, 0, paddings, a.padding.Length, b.padding.Length);
            Array.Copy(a.srcImgIdxs, srcImgIdxs, a.srcImgIdxs.Length);
            Array.Copy(b.srcImgIdxs, 0, srcImgIdxs, a.srcImgIdxs.Length, b.srcImgIdxs.Length);
            Array.Copy(a.rects, rects, a.rects.Length);
            for (int i = 0; i < a.rects.Length; i++)
            {
                Rect r = a.rects[i];
                r.x = AatlasToFinal.x + r.x * AatlasToFinal.width;
                r.y = AatlasToFinal.y + r.y * AatlasToFinal.height;
                r.width *= AatlasToFinal.width;
                r.height *= AatlasToFinal.height;
                rects[i] = r;
                srcImgIdxs[i] = a.srcImgIdxs[i];
            }
            for (int i = 0; i < b.rects.Length; i++)
            {
                Rect r = b.rects[i];
                r.x = BatlasToFinal.x + r.x * BatlasToFinal.width;
                r.y = BatlasToFinal.y + r.y * BatlasToFinal.height;
                r.width *= BatlasToFinal.width;
                r.height *= BatlasToFinal.height;
                rects[a.rects.Length + i] = r;
                srcImgIdxs[a.rects.Length + i] = b.srcImgIdxs[i];
            }
            AtlasPackingResult res = new AtlasPackingResult(paddings);
            res.atlasX = atlasX;
            res.atlasY = atlasY;
            res.padding = paddings;
            res.rects = rects;
            res.srcImgIdxs = srcImgIdxs;
            res.CalcUsedWidthAndHeight();
            return res;
        }
    }
}
