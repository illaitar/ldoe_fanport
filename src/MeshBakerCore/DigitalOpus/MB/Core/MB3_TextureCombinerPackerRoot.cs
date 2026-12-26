// PORTED_CLASS: DigitalOpus.MB.Core.MB3_TextureCombinerPackerRoot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    internal abstract class MB3_TextureCombinerPackerRoot : MB_ITextureCombinerPacker
    {
        public abstract bool Validate(MB3_TextureCombinerPipeline.TexturePipelineData data);

        // PORTED_RVA: 0x8d23280
        internal static void CreateTemporaryTexturesForAtlas(List<MB_TexSet> distinctMaterialTextures, MB3_TextureCombiner combiner, int propIdx, MB3_TextureCombinerPipeline.TexturePipelineData data)
        {
            for (int texSetIdx = 0; texSetIdx < data.distinctMaterialTextures.Count; texSetIdx++)
            {
                MB_TexSet txs = data.distinctMaterialTextures[texSetIdx];
                MeshBakerMaterialTexture matTex = txs.ts[propIdx];
                if (matTex.isNull)
                {
                    Color col = data.nonTexturePropertyBlender.GetColorForTemporaryTexture(txs.matsAndGOs.mats[0].mat, data.texPropertyNames[propIdx]);
                    txs.CreateColoredTexToReplaceNull(data.texPropertyNames[propIdx].name, propIdx, false, combiner, col, data.texPropertyNames[propIdx].isNormalMap);
                }
            }
        }

        // PORTED_RVA: 0x8d23634
        internal static void SaveAtlasAndConfigureResultMaterial(MB3_TextureCombinerPipeline.TexturePipelineData data, MB2_EditorMethodsInterface textureEditorMethods, Texture2D atlas, ShaderTextureProperty property, int propIdx)
        {
            bool doAnySrcMatsHaveProperty = MB3_TextureCombinerPipeline._DoAnySrcMatsHaveProperty(propIdx, data.allTexturesAreNullAndSameColor);
            if (data._saveAtlasesAsAssets && textureEditorMethods != null)
            {
                textureEditorMethods.SaveAtlasToAssetDatabase(atlas, property, propIdx, doAnySrcMatsHaveProperty, data.resultMaterial);
            }
            else if (doAnySrcMatsHaveProperty)
            {
                data.resultMaterial.SetTexture(property.name, atlas);
            }
            if (doAnySrcMatsHaveProperty)
            {
                data.resultMaterial.SetTextureOffset(property.name, Vector2.zero);
                data.resultMaterial.SetTextureScale(property.name, Vector2.one);
            }
        }

        // PORTED_RVA: 0x8d2382c
        public static AtlasPackingResult[] CalculateAtlasRectanglesStatic(MB3_TextureCombinerPipeline.TexturePipelineData data, bool doMultiAtlas, MB2_LogLevel LOG_LEVEL)
        {
            List<Vector2> imageSizes = new List<Vector2>();
            for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
            {
                imageSizes.Add(new Vector2(data.distinctMaterialTextures[i].idealWidth_pix, data.distinctMaterialTextures[i].idealHeight_pix));
            }
            MB2_TexturePacker tp = MB3_TextureCombinerPipeline.CreateTexturePacker(data._packingAlgorithm);
            tp.atlasMustBePowerOfTwo = data._meshBakerTexturePackerForcePowerOfTwo;
            List<AtlasPadding> paddings = new List<AtlasPadding>();
            for (int i = 0; i < imageSizes.Count; i++)
            {
                AtlasPadding padding = default(AtlasPadding);
                padding.topBottom = data._atlasPadding_pix;
                padding.leftRight = data._atlasPadding_pix;
                if (data._packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal)
                {
                    padding.leftRight = 0;
                }
                if (data._packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical)
                {
                    padding.topBottom = 0;
                }
                paddings.Add(padding);
            }
            return tp.GetRects(imageSizes, paddings, data._maxAtlasWidth, data._maxAtlasHeight, doMultiAtlas);
        }

        // PORTED_RVA: 0x8d23b10
        public virtual IEnumerator ConvertTexturesToReadableFormats(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
            {
                for (int j = 0; j < data.texPropertyNames.Count; j++)
                {
                    MeshBakerMaterialTexture ts = data.distinctMaterialTextures[i].ts[j];
                    if (!ts.isNull && textureEditorMethods != null)
                    {
                        Texture tx = ts.GetTexture2D();
                        if (progressInfo != null)
                        {
                            progressInfo(string.Format("Convert texture {0} to readable format ", tx), 0.5f);
                        }
                        textureEditorMethods.ConvertTextureFormat_DefaultPlatform((Texture2D)tx, TextureFormat.RGBA32, data.texPropertyNames[j].isNormalMap);
                    }
                }
            }
            yield break;
        }

        // PORTED_RVA: 0x8d23bd4
        public virtual AtlasPackingResult[] CalculateAtlasRectangles(MB3_TextureCombinerPipeline.TexturePipelineData data, bool doMultiAtlas, MB2_LogLevel LOG_LEVEL)
        {
            return CalculateAtlasRectanglesStatic(data, doMultiAtlas, LOG_LEVEL);
        }

        public abstract IEnumerator CreateAtlases(ProgressUpdateDelegate progressInfo, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, AtlasPackingResult packedAtlasRects, Texture2D[] atlases, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL);

        // PORTED_RVA: 0x8d23be0
        protected MB3_TextureCombinerPackerRoot()
        {
        }
    }
}
