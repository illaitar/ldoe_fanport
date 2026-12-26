// PORTED_CLASS: DigitalOpus.MB.Core.MatAndTransformToMerged
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MatAndTransformToMerged
    {
        public Material mat;
        public string objName;

        public DRect obUVRectIfTilingSame { get; private set; }
        public DRect samplingRectMatAndUVTiling { get; private set; }
        public DRect materialTiling { get; private set; }

        // PORTED_RVA: 0x8d27fe4
        public MatAndTransformToMerged(DRect obUVrect, bool fixOutOfBoundsUVs, Material m)
        {
            _init(obUVrect, fixOutOfBoundsUVs, m);
        }

        // PORTED_RVA: 0x8d28048
        private void _init(DRect obUVrect, bool fixOutOfBoundsUVs, Material m)
        {
            if (fixOutOfBoundsUVs)
            {
                obUVRectIfTilingSame = obUVrect;
            }
            else
            {
                obUVRectIfTilingSame = new DRect(0f, 0f, 1f, 1f);
            }
            mat = m;
        }

        // PORTED_RVA: 0x8d280b4
        public override bool Equals(object obj)
        {
            if (obj is MatAndTransformToMerged)
            {
                MatAndTransformToMerged o = (MatAndTransformToMerged)obj;
                if (o.mat == mat && o.obUVRectIfTilingSame == obUVRectIfTilingSame)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8d28198
        public override int GetHashCode()
        {
            return mat.GetHashCode() ^ obUVRectIfTilingSame.GetHashCode() ^ samplingRectMatAndUVTiling.GetHashCode();
        }

        // PORTED_RVA: 0x8d28218
        public string GetMaterialName()
        {
            if (mat != null)
            {
                return mat.name;
            }
            if (objName != null)
            {
                return string.Format("[matFor: {0}]", objName);
            }
            return "Unknown";
        }

        // PORTED_RVA: 0x8d282e4
        public void AssignInitialValuesForMaterialTilingAndSamplingRectMatAndUVTiling(bool allTexturesUseSameMatTiling, DRect matTiling)
        {
            if (allTexturesUseSameMatTiling)
            {
                materialTiling = matTiling;
            }
            else
            {
                materialTiling = new DRect(0f, 0f, 1f, 1f);
            }
            DRect obUV = obUVRectIfTilingSame;
            DRect mt = materialTiling;
            samplingRectMatAndUVTiling = MB3_UVTransformUtility.CombineTransforms(ref obUV, ref mt);
        }
    }
}
