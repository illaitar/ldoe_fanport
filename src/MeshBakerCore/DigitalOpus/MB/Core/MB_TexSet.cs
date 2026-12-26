#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_TexSet
    {
        private interface PipelineVariation
        {
            void GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect);
            void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(MB_TextureTilingTreatment newTilingTreatment);
            Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex);
            void AdjustResultMaterialNonTextureProperties(Material resultMaterial, List<ShaderTextureProperty> props);
        }

        private class PipelineVariationAllTexturesUseSameMatTiling : PipelineVariation
        {
            private MB_TexSet texSet;

            // PORTED_RVA: 0x8d28a98
            public PipelineVariationAllTexturesUseSameMatTiling(MB_TexSet ts)
            {
                texSet = ts;
            }

            // PORTED_RVA: 0x8d2956c
            public void GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect)
            {
                propsUseDifferntTiling_obUVRect = new Rect(0f, 0f, 0f, 0f);
                allPropsUseSameTiling_encapsulatingSamplingRect = texSet.GetEncapsulatingSamplingRectIfTilingSame();
                if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeX)
                {
                    allPropsUseSameTiling_encapsulatingSamplingRect.x = 0f;
                    allPropsUseSameTiling_encapsulatingSamplingRect.width = 1f;
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeY)
                {
                    allPropsUseSameTiling_encapsulatingSamplingRect.y = 0f;
                    allPropsUseSameTiling_encapsulatingSamplingRect.height = 1f;
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeXY)
                {
                    allPropsUseSameTiling_encapsulatingSamplingRect = new Rect(0f, 0f, 1f, 1f);
                }
            }

            // PORTED_RVA: 0x8d29658
            public void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(MB_TextureTilingTreatment newTilingTreatment)
            {
                if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeX)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.width = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeY)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.height = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeXY)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.width = 1.0;
                        r.height = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
            }

            // PORTED_RVA: 0x8d29764
            public Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex)
            {
                return texSet.matsAndGOs.mats[materialIndex].materialTiling.GetRect();
            }

            // PORTED_RVA: 0x8d297fc
            public void AdjustResultMaterialNonTextureProperties(Material resultMaterial, List<ShaderTextureProperty> props)
            {
            }
        }

        private class PipelineVariationSomeTexturesUseDifferentMatTiling : PipelineVariation
        {
            private MB_TexSet texSet;

            // PORTED_RVA: 0x8d285b4
            public PipelineVariationSomeTexturesUseDifferentMatTiling(MB_TexSet ts)
            {
                texSet = ts;
            }

            // PORTED_RVA: 0x8d29800
            public void GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect)
            {
                allPropsUseSameTiling_encapsulatingSamplingRect = new Rect(0f, 0f, 0f, 0f);
                propsUseDifferntTiling_obUVRect = texSet.obUVrect.GetRect();
                if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeX)
                {
                    propsUseDifferntTiling_obUVRect.x = 0f;
                    propsUseDifferntTiling_obUVRect.width = 1f;
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeY)
                {
                    propsUseDifferntTiling_obUVRect.y = 0f;
                    propsUseDifferntTiling_obUVRect.height = 1f;
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeXY)
                {
                    propsUseDifferntTiling_obUVRect = new Rect(0f, 0f, 1f, 1f);
                }
            }

            // PORTED_RVA: 0x8d29910
            public void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(MB_TextureTilingTreatment newTilingTreatment)
            {
                if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeX)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.width = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeY)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.height = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
                else if (texSet.tilingTreatment == MB_TextureTilingTreatment.edgeToEdgeXY)
                {
                    for (int i = 0; i < texSet.ts.Length; i++)
                    {
                        DRect r = texSet.ts[i].GetEncapsulatingSamplingRect();
                        r.width = 1.0;
                        r.height = 1.0;
                        texSet.ts[i].SetEncapsulatingSamplingRect(texSet, r);
                    }
                }
            }

            // PORTED_RVA: 0x8d29a1c
            public Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex)
            {
                return new Rect(0f, 0f, 0f, 0f);
            }

            // PORTED_RVA: 0x8d29a30
            public void AdjustResultMaterialNonTextureProperties(Material resultMaterial, List<ShaderTextureProperty> props)
            {
                if (texSet.thisIsOnlyTexSetInAtlas)
                {
                    for (int i = 0; i < props.Count; i++)
                    {
                        if (resultMaterial.HasProperty(props[i].name))
                        {
                            resultMaterial.SetTextureOffset(props[i].name, texSet.ts[i].matTilingRect.min);
                            resultMaterial.SetTextureScale(props[i].name, texSet.ts[i].matTilingRect.size);
                        }
                    }
                }
            }
        }

        public MeshBakerMaterialTexture[] ts;
        public MatsAndGOs matsAndGOs;
        public int idealWidth_pix;
        public int idealHeight_pix;
        private PipelineVariation pipelineVariation;

        public bool allTexturesUseSameMatTiling { get; private set; }
        public bool thisIsOnlyTexSetInAtlas { get; private set; }
        public MB_TextureTilingTreatment tilingTreatment { get; private set; }
        public Vector2 obUVoffset { get; private set; }
        public Vector2 obUVscale { get; private set; }

        internal DRect obUVrect
        {
            // PORTED_RVA: 0x8d283c0
            get => new DRect(obUVoffset, obUVscale);
        }

        // PORTED_RVA: 0x8d283f8
        public MB_TexSet(MeshBakerMaterialTexture[] tss, Vector2 uvOffset, Vector2 uvScale, MB_TextureTilingTreatment treatment)
        {
            ts = tss;
            tilingTreatment = treatment;
            obUVoffset = uvOffset;
            obUVscale = uvScale;
            allTexturesUseSameMatTiling = false;
            thisIsOnlyTexSetInAtlas = false;
            matsAndGOs = new MatsAndGOs();
            matsAndGOs.mats = new List<MatAndTransformToMerged>();
            matsAndGOs.gos = new List<GameObject>();
            pipelineVariation = new PipelineVariationSomeTexturesUseDifferentMatTiling(this);
        }

        // PORTED_RVA: 0x8d285e4
        internal bool IsEqual(object obj, bool fixOutOfBoundsUVs, MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender)
        {
            if (!(obj is MB_TexSet))
            {
                return false;
            }
            MB_TexSet other = (MB_TexSet)obj;
            if (other.ts.Length != ts.Length)
            {
                return false;
            }
            for (int i = 0; i < ts.Length; i++)
            {
                if (ts[i].matTilingRect != other.ts[i].matTilingRect)
                {
                    return false;
                }
                if (!ts[i].AreTexturesEqual(other.ts[i]))
                {
                    return false;
                }
                if (!resultMaterialTextureBlender.NonTexturePropertiesAreEqual(matsAndGOs.mats[0].mat, other.matsAndGOs.mats[0].mat))
                {
                    return false;
                }
            }
            if (fixOutOfBoundsUVs)
            {
                if (obUVoffset.x != other.obUVoffset.x || obUVoffset.y != other.obUVoffset.y || obUVscale.x != other.obUVscale.x || obUVscale.y != other.obUVscale.y)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d288b8
        public Vector2 GetMaxRawTextureHeightWidth()
        {
            Vector2 max = new Vector2(0f, 0f);
            for (int i = 0; i < ts.Length; i++)
            {
                MeshBakerMaterialTexture t = ts[i];
                if (!t.isNull)
                {
                    max.x = Mathf.Max(max.x, (float)t.width);
                    max.y = Mathf.Max(max.y, (float)t.height);
                }
            }
            return max;
        }

        // PORTED_RVA: 0x8d28958
        private Rect GetEncapsulatingSamplingRectIfTilingSame()
        {
            if (ts.Length > 0)
            {
                return ts[0].GetEncapsulatingSamplingRect().GetRect();
            }
            return new Rect(0f, 0f, 0f, 0f);
        }

        // PORTED_RVA: 0x8d289c0
        public void SetEncapsulatingSamplingRectWhenMergingTexSets(DRect newEncapsulatingSamplingRect)
        {
            for (int i = 0; i < ts.Length; i++)
            {
                ts[i].SetEncapsulatingSamplingRect(this, newEncapsulatingSamplingRect);
            }
        }

        // PORTED_RVA: 0x8d23594
        public void CreateColoredTexToReplaceNull(string propName, int propIdx, bool considerMeshUVs, MB3_TextureCombiner combiner, Color col, bool isLinear)
        {
            MeshBakerMaterialTexture matTex = ts[propIdx];
            Texture2D t = combiner._createTemporaryTexture(propName, 16, 16, TextureFormat.ARGB32, true, isLinear);
            matTex.t = t;
            MB_Utility.setSolidColor(matTex.GetTexture2D(), col);
        }

        // PORTED_RVA: 0x8d28a14
        public void SetThisIsOnlyTexSetInAtlasTrue()
        {
            thisIsOnlyTexSetInAtlas = true;
        }

        // PORTED_RVA: 0x8d28a20
        public void SetAllTexturesUseSameMatTilingTrue()
        {
            allTexturesUseSameMatTiling = true;
            pipelineVariation = new PipelineVariationAllTexturesUseSameMatTiling(this);
        }

        // PORTED_RVA: 0x8d28ac8
        public void AdjustResultMaterialNonTextureProperties(Material resultMaterial, List<ShaderTextureProperty> props)
        {
            pipelineVariation.AdjustResultMaterialNonTextureProperties(resultMaterial, props);
        }

        // PORTED_RVA: 0x8d28b84
        public void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(MB_TextureTilingTreatment newTilingTreatment)
        {
            tilingTreatment = newTilingTreatment;
            pipelineVariation.SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(newTilingTreatment);
        }

        // PORTED_RVA: 0x8d28c34
        internal void GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect)
        {
            pipelineVariation.GetRectsForTextureBakeResults(out allPropsUseSameTiling_encapsulatingSamplingRect, out propsUseDifferntTiling_obUVRect);
        }

        // PORTED_RVA: 0x8d28cec
        internal Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex)
        {
            return pipelineVariation.GetMaterialTilingRectForTextureBakerResults(materialIndex);
        }

        // PORTED_RVA: 0x8d28d98
        internal void CalcInitialFullSamplingRects(bool fixOutOfBoundsUVs)
        {
            DRect r = new DRect(0f, 0f, 1f, 1f);
            if (fixOutOfBoundsUVs)
            {
                r = obUVrect;
            }
            for (int propIdx = 0; propIdx < ts.Length; propIdx++)
            {
                if (!ts[propIdx].isNull)
                {
                    DRect matTiling = ts[propIdx].matTilingRect;
                    DRect obUV = fixOutOfBoundsUVs ? obUVrect : new DRect(0.0, 0.0, 1.0, 1.0);
                    ts[propIdx].SetEncapsulatingSamplingRect(this, MB3_UVTransformUtility.CombineTransforms(ref obUV, ref matTiling));
                    r = ts[propIdx].GetEncapsulatingSamplingRect();
                }
            }
            for (int propIdx = 0; propIdx < ts.Length; propIdx++)
            {
                if (ts[propIdx].isNull)
                {
                    ts[propIdx].SetEncapsulatingSamplingRect(this, r);
                }
            }
        }

        // PORTED_RVA: 0x8d28f70
        internal void CalcMatAndUVSamplingRects()
        {
            DRect matTiling = new DRect(0f, 0f, 1f, 1f);
            if (allTexturesUseSameMatTiling)
            {
                for (int propIdx = 0; propIdx < ts.Length; propIdx++)
                {
                    if (!ts[propIdx].isNull)
                    {
                        matTiling = ts[propIdx].matTilingRect;
                        break;
                    }
                }
            }
            for (int i = 0; i < matsAndGOs.mats.Count; i++)
            {
                matsAndGOs.mats[i].AssignInitialValuesForMaterialTilingAndSamplingRectMatAndUVTiling(allTexturesUseSameMatTiling, matTiling);
            }
        }

        // PORTED_RVA: 0x8d290ac
        public bool AllTexturesAreSameForMerge(MB_TexSet other, bool considerNonTextureProperties, MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender)
        {
            if (other.ts.Length != ts.Length)
            {
                return false;
            }
            if (!other.allTexturesUseSameMatTiling || !allTexturesUseSameMatTiling)
            {
                return false;
            }
            int idxOfFirstNotNull = -1;
            for (int i = 0; i < ts.Length; i++)
            {
                if (!ts[i].AreTexturesEqual(other.ts[i]))
                {
                    return false;
                }
                if (idxOfFirstNotNull == -1 && !ts[i].isNull)
                {
                    idxOfFirstNotNull = i;
                }
                if (considerNonTextureProperties && !resultMaterialTextureBlender.NonTexturePropertiesAreEqual(matsAndGOs.mats[0].mat, other.matsAndGOs.mats[0].mat))
                {
                    return false;
                }
            }
            if (idxOfFirstNotNull != -1)
            {
                for (int i = 0; i < ts.Length; i++)
                {
                    if (!ts[i].AreTexturesEqual(other.ts[i]))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d292b8
        internal string GetDescription()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("[GAME_OBJS=");
            for (int i = 0; i < matsAndGOs.gos.Count; i++)
            {
                sb.AppendFormat("{0},", matsAndGOs.gos[i].name);
            }
            sb.AppendFormat("MATS=");
            for (int i = 0; i < matsAndGOs.mats.Count; i++)
            {
                sb.AppendFormat("{0},", matsAndGOs.mats[i].GetMaterialName());
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}
