// PORTED_CLASS: DigitalOpus.MB.Core.MB3_TextureCombinerMerging
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_TextureCombinerMerging
    {
        public static bool DO_INTEGRITY_CHECKS;
        private bool _HasBeenInitialized;
        private bool _considerNonTextureProperties;
        private MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender;
        private bool fixOutOfBoundsUVs = true;
        public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
        private static bool LOG_LEVEL_TRACE_MERGE_MAT_SUBRECTS;

        // PORTED_RVA: 0x8d29bd4
        public static Rect BuildTransformMeshUV2AtlasRect(bool considerMeshUVs, Rect _atlasRect, Rect _obUVRect, Rect _sourceMaterialTiling, Rect _encapsulatingRect)
        {
            DRect atlasRect = new DRect(_atlasRect);
            DRect obUVRect;
            if (considerMeshUVs)
            {
                obUVRect = new DRect(_obUVRect);
            }
            else
            {
                obUVRect = new DRect(0.0, 0.0, 1.0, 1.0);
            }
            DRect sourceMaterialTiling = new DRect(_sourceMaterialTiling);
            DRect encapsulatingRect = new DRect(_encapsulatingRect);
            DRect invEncapsulatingRect = MB3_UVTransformUtility.InverseTransform(ref encapsulatingRect);
            DRect invObUVRect = MB3_UVTransformUtility.InverseTransform(ref obUVRect);
            DRect combined = MB3_UVTransformUtility.CombineTransforms(ref obUVRect, ref sourceMaterialTiling);
            DRect shift = MB3_UVTransformUtility.GetShiftTransformToFitBinA(ref encapsulatingRect, ref combined);
            combined = MB3_UVTransformUtility.CombineTransforms(ref combined, ref shift);
            DRect combinedInEncapsulating = MB3_UVTransformUtility.CombineTransforms(ref combined, ref invEncapsulatingRect);
            DRect res = MB3_UVTransformUtility.CombineTransforms(ref invObUVRect, ref combinedInEncapsulating);
            res = MB3_UVTransformUtility.CombineTransforms(ref res, ref atlasRect);
            return res.GetRect();
        }

        // PORTED_RVA: 0x8d29db0
        public MB3_TextureCombinerMerging(bool considerNonTextureProps, MB3_TextureCombinerNonTextureProperties resultMaterialTexBlender, bool fixObUVs, MB2_LogLevel logLevel)
        {
            LOG_LEVEL = logLevel;
            _considerNonTextureProperties = considerNonTextureProps;
            resultMaterialTextureBlender = resultMaterialTexBlender;
            fixOutOfBoundsUVs = fixObUVs;
        }

        // PORTED_RVA: 0x8d29e14
        public void MergeOverlappingDistinctMaterialTexturesAndCalcMaterialSubrects(List<MB_TexSet> distinctMaterialTextures)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("MergeOverlappingDistinctMaterialTexturesAndCalcMaterialSubrects num atlas rects" + distinctMaterialTextures.Count);
            }
            int numMerged = 0;
            for (int i = 0; i < distinctMaterialTextures.Count; i++)
            {
                MB_TexSet tx = distinctMaterialTextures[i];
                int idxOfFirstNotNull = -1;
                bool allAreSame = true;
                DRect firstRect = default(DRect);
                for (int propIdx = 0; propIdx < tx.ts.Length; propIdx++)
                {
                    if (idxOfFirstNotNull != -1)
                    {
                        if (!tx.ts[propIdx].isNull && firstRect != tx.ts[propIdx].matTilingRect)
                        {
                            allAreSame = false;
                        }
                    }
                    else if (!tx.ts[propIdx].isNull)
                    {
                        idxOfFirstNotNull = propIdx;
                        firstRect = tx.ts[propIdx].matTilingRect;
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug || LOG_LEVEL_TRACE_MERGE_MAT_SUBRECTS)
                {
                    if (allAreSame)
                    {
                        Debug.LogFormat("TextureSet {0} allTexturesUseSameMatTiling = {1}", i, allAreSame);
                    }
                    else
                    {
                        Debug.Log(string.Format("Textures in material(s) do not all use the same material tiling. This set of textures will not be considered for merge: {0} ", tx.GetDescription()));
                    }
                }
                if (allAreSame)
                {
                    tx.SetAllTexturesUseSameMatTilingTrue();
                }
            }
            for (int i = 0; i < distinctMaterialTextures.Count; i++)
            {
                MB_TexSet tx = distinctMaterialTextures[i];
                for (int j = 0; j < tx.matsAndGOs.mats.Count; j++)
                {
                    if (tx.matsAndGOs.gos.Count > 0)
                    {
                        tx.matsAndGOs.mats[j].objName = tx.matsAndGOs.gos[0].name;
                    }
                    else if (tx.ts[0] != null)
                    {
                        tx.matsAndGOs.mats[j].objName = string.Format("[objWithTx:{0} atlasBlock:{1} matIdx{2}]", tx.ts[0].GetTexName(), i, j);
                    }
                    else
                    {
                        tx.matsAndGOs.mats[j].objName = string.Format("[objWithTx:{0} atlasBlock:{1} matIdx{2}]", "Unknown", i, j);
                    }
                }
                tx.CalcInitialFullSamplingRects(fixOutOfBoundsUVs);
                tx.CalcMatAndUVSamplingRects();
            }
            _HasBeenInitialized = true;
            List<int> markedForDeletion = new List<int>();
            for (int i = 0; i < distinctMaterialTextures.Count; i++)
            {
                MB_TexSet tx2 = distinctMaterialTextures[i];
                for (int j = i + 1; j < distinctMaterialTextures.Count; j++)
                {
                    MB_TexSet tx1 = distinctMaterialTextures[j];
                    if (tx1.AllTexturesAreSameForMerge(tx2, _considerNonTextureProperties, resultMaterialTextureBlender))
                    {
                        double curArea = 0.0;
                        double mergedArea = 0.0;
                        DRect merged = default(DRect);
                        int idxOfFirstNotNull = -1;
                        for (int propIdx = 0; propIdx < tx2.ts.Length; propIdx++)
                        {
                            if (!tx2.ts[propIdx].isNull && idxOfFirstNotNull == -1)
                            {
                                idxOfFirstNotNull = propIdx;
                            }
                        }
                        DRect r1 = default(DRect);
                        DRect r2 = default(DRect);
                        if (idxOfFirstNotNull != -1)
                        {
                            r1 = tx1.matsAndGOs.mats[0].samplingRectMatAndUVTiling;
                            for (int k = 1; k < tx1.matsAndGOs.mats.Count; k++)
                            {
                                DRect mRect = tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling;
                                r1 = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r1, ref mRect);
                            }
                            r2 = tx2.matsAndGOs.mats[0].samplingRectMatAndUVTiling;
                            for (int k = 1; k < tx2.matsAndGOs.mats.Count; k++)
                            {
                                DRect mRect = tx2.matsAndGOs.mats[k].samplingRectMatAndUVTiling;
                                r2 = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r2, ref mRect);
                            }
                            merged = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r1, ref r2);
                            curArea += r1.width * r1.height + r2.width * r2.height;
                            mergedArea += merged.width * merged.height;
                        }
                        else
                        {
                            merged = new DRect(0f, 0f, 1f, 1f);
                        }
                        if (mergedArea < curArea)
                        {
                            numMerged++;
                            StringBuilder sb = null;
                            if (LOG_LEVEL >= MB2_LogLevel.info)
                            {
                                sb = new StringBuilder();
                                sb.AppendFormat("About To Merge:\n   TextureSet1 {0}\n   TextureSet2 {1}\n", tx1.GetDescription(), tx2.GetDescription());
                                if (LOG_LEVEL >= MB2_LogLevel.trace)
                                {
                                    for (int k = 0; k < tx1.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx1 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx1.matsAndGOs.mats[k].mat, tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx1.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                    for (int k = 0; k < tx2.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx2 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx2.matsAndGOs.mats[k].mat, tx2.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx2.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                }
                            }
                            for (int k = 0; k < tx2.matsAndGOs.gos.Count; k++)
                            {
                                if (!tx1.matsAndGOs.gos.Contains(tx2.matsAndGOs.gos[k]))
                                {
                                    tx1.matsAndGOs.gos.Add(tx2.matsAndGOs.gos[k]);
                                }
                            }
                            for (int k = 0; k < tx2.matsAndGOs.mats.Count; k++)
                            {
                                tx1.matsAndGOs.mats.Add(tx2.matsAndGOs.mats[k]);
                            }
                            tx1.SetEncapsulatingSamplingRectWhenMergingTexSets(merged);
                            if (!markedForDeletion.Contains(i))
                            {
                                markedForDeletion.Add(i);
                            }
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                if (LOG_LEVEL >= MB2_LogLevel.trace)
                                {
                                    sb.AppendFormat("=== After Merge TextureSet {0}\n", tx1.GetDescription());
                                    for (int k = 0; k < tx1.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx1 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx1.matsAndGOs.mats[k].mat, tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx1.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                    if (DO_INTEGRITY_CHECKS)
                                    {
                                        DoIntegrityCheckMergedEncapsulatingSamplingRects(distinctMaterialTextures);
                                    }
                                }
                                Debug.Log(sb.ToString());
                            }
                            break;
                        }
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log(string.Format("Considered merging {0} and {1} but there was not enough overlap. It is more efficient to bake these to separate rectangles.", tx1.GetDescription() + r1.ToString(), tx2.GetDescription() + r2.ToString()));
                        }
                    }
                }
            }
            for (int i = markedForDeletion.Count - 1; i >= 0; i--)
            {
                distinctMaterialTextures.RemoveAt(markedForDeletion[i]);
            }
            markedForDeletion.Clear();
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("MergeOverlappingDistinctMaterialTexturesAndCalcMaterialSubrects complete merged {0} now have {1}", numMerged, distinctMaterialTextures.Count));
            }
            if (DO_INTEGRITY_CHECKS)
            {
                DoIntegrityCheckMergedEncapsulatingSamplingRects(distinctMaterialTextures);
            }
        }

        // PORTED_RVA: 0x8d2b860
        public void MergeDistinctMaterialTexturesThatWouldExceedMaxAtlasSizeAndCalcMaterialSubrects(List<MB_TexSet> distinctMaterialTextures, int maxAtlasSize)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("MergeDistinctMaterialTexturesThatWouldExceedMaxAtlasSizeAndCalcMaterialSubrects num atlas rects" + distinctMaterialTextures.Count);
            }
            int numMerged = 0;
            List<int> markedForDeletion = new List<int>();
            for (int i = 0; i < distinctMaterialTextures.Count; i++)
            {
                MB_TexSet tx2 = distinctMaterialTextures[i];
                for (int j = i + 1; j < distinctMaterialTextures.Count; j++)
                {
                    MB_TexSet tx1 = distinctMaterialTextures[j];
                    if (tx1.AllTexturesAreSameForMerge(tx2, _considerNonTextureProperties, resultMaterialTextureBlender))
                    {
                        DRect merged = default(DRect);
                        int idxOfFirstNotNull = -1;
                        for (int propIdx = 0; propIdx < tx2.ts.Length; propIdx++)
                        {
                            if (!tx2.ts[propIdx].isNull && idxOfFirstNotNull == -1)
                            {
                                idxOfFirstNotNull = propIdx;
                            }
                        }
                        DRect r1 = default(DRect);
                        DRect r2 = default(DRect);
                        if (idxOfFirstNotNull != -1)
                        {
                            r1 = tx1.matsAndGOs.mats[0].samplingRectMatAndUVTiling;
                            for (int k = 1; k < tx1.matsAndGOs.mats.Count; k++)
                            {
                                DRect mRect = tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling;
                                r1 = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r1, ref mRect);
                            }
                            r2 = tx2.matsAndGOs.mats[0].samplingRectMatAndUVTiling;
                            for (int k = 1; k < tx2.matsAndGOs.mats.Count; k++)
                            {
                                DRect mRect = tx2.matsAndGOs.mats[k].samplingRectMatAndUVTiling;
                                r2 = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r2, ref mRect);
                            }
                            merged = MB3_UVTransformUtility.GetEncapsulatingRectShifted(ref r1, ref r2);
                        }
                        else
                        {
                            merged = new DRect(0f, 0f, 1f, 1f);
                        }
                        Vector2 maxRaw = tx1.GetMaxRawTextureHeightWidth();
                        if (merged.width * (double)maxRaw.x > (double)maxAtlasSize || merged.height * (double)maxRaw.y > (double)maxAtlasSize)
                        {
                            numMerged++;
                            StringBuilder sb = null;
                            if (LOG_LEVEL >= MB2_LogLevel.info)
                            {
                                sb = new StringBuilder();
                                sb.AppendFormat("About To Merge:\n   TextureSet1 {0}\n   TextureSet2 {1}\n", tx1.GetDescription(), tx2.GetDescription());
                                if (LOG_LEVEL >= MB2_LogLevel.trace)
                                {
                                    for (int k = 0; k < tx1.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx1 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx1.matsAndGOs.mats[k].mat, tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx1.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                    for (int k = 0; k < tx2.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx2 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx2.matsAndGOs.mats[k].mat, tx2.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx2.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                }
                            }
                            for (int k = 0; k < tx2.matsAndGOs.gos.Count; k++)
                            {
                                if (!tx1.matsAndGOs.gos.Contains(tx2.matsAndGOs.gos[k]))
                                {
                                    tx1.matsAndGOs.gos.Add(tx2.matsAndGOs.gos[k]);
                                }
                            }
                            for (int k = 0; k < tx2.matsAndGOs.mats.Count; k++)
                            {
                                tx1.matsAndGOs.mats.Add(tx2.matsAndGOs.mats[k]);
                            }
                            tx1.SetEncapsulatingSamplingRectWhenMergingTexSets(merged);
                            if (!markedForDeletion.Contains(i))
                            {
                                markedForDeletion.Add(i);
                            }
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                if (LOG_LEVEL >= MB2_LogLevel.trace)
                                {
                                    sb.AppendFormat("=== After Merge TextureSet {0}\n", tx1.GetDescription());
                                    for (int k = 0; k < tx1.matsAndGOs.mats.Count; k++)
                                    {
                                        sb.AppendFormat("tx1 Mat {0} matAndMeshUVRect {1} fullSamplingRect {2}\n", tx1.matsAndGOs.mats[k].mat, tx1.matsAndGOs.mats[k].samplingRectMatAndUVTiling, tx1.ts[0].GetEncapsulatingSamplingRect());
                                    }
                                    if (DO_INTEGRITY_CHECKS)
                                    {
                                        DoIntegrityCheckMergedEncapsulatingSamplingRects(distinctMaterialTextures);
                                    }
                                }
                                Debug.Log(sb.ToString());
                            }
                            break;
                        }
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log(string.Format("Considered merging {0} and {1} but there was not enough overlap. It is more efficient to bake these to separate rectangles.", tx1.GetDescription() + r1.ToString(), tx2.GetDescription() + r2.ToString()));
                        }
                    }
                }
            }
            for (int i = markedForDeletion.Count - 1; i >= 0; i--)
            {
                distinctMaterialTextures.RemoveAt(markedForDeletion[i]);
            }
            markedForDeletion.Clear();
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("MergeDistinctMaterialTexturesThatWouldExceedMaxAtlasSizeAndCalcMaterialSubrects complete merged {0} now have {1}", numMerged, distinctMaterialTextures.Count));
            }
            if (DO_INTEGRITY_CHECKS)
            {
                DoIntegrityCheckMergedEncapsulatingSamplingRects(distinctMaterialTextures);
            }
        }

        // PORTED_RVA: 0x8d2aff0
        public void DoIntegrityCheckMergedEncapsulatingSamplingRects(List<MB_TexSet> distinctMaterialTextures)
        {
            if (!DO_INTEGRITY_CHECKS)
            {
                return;
            }
            for (int i = 0; i < distinctMaterialTextures.Count; i++)
            {
                MB_TexSet tx = distinctMaterialTextures[i];
                if (!tx.allTexturesUseSameMatTiling)
                {
                    continue;
                }
                for (int j = 0; j < tx.matsAndGOs.mats.Count; j++)
                {
                    MatAndTransformToMerged mat = tx.matsAndGOs.mats[j];
                    DRect uvR = mat.obUVRectIfTilingSame;
                    DRect matR = mat.materialTiling;
                    if (!MB2_TextureBakeResults.IsMeshAndMaterialRectEnclosedByAtlasRect(tx.tilingTreatment, uvR.GetRect(), matR.GetRect(), tx.ts[0].GetEncapsulatingSamplingRect().GetRect(), MB2_LogLevel.info))
                    {
                        Debug.LogErrorFormat("mesh " + tx.matsAndGOs.mats[j].objName + "\n uv=" + uvR.ToString() + "\n mat=" + matR.GetRect().ToString("f5") + "\n samplingRect=" + tx.matsAndGOs.mats[j].samplingRectMatAndUVTiling.GetRect().ToString("f4") + "\n encapsulatingRect " + tx.ts[0].GetEncapsulatingSamplingRect().GetRect().ToString("f4") + "\n");
                        Debug.LogErrorFormat(string.Format("Integrity check failed. " + tx.matsAndGOs.mats[j].objName + " Encapsulating sampling rect failed to contain potentialRect\n"));
                        MB2_TextureBakeResults.IsMeshAndMaterialRectEnclosedByAtlasRect(tx.tilingTreatment, uvR.GetRect(), matR.GetRect(), tx.ts[0].GetEncapsulatingSamplingRect().GetRect(), MB2_LogLevel.trace);
                    }
                }
            }
        }
    }
}
