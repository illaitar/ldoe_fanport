// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceConfiguration
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    [DisallowMultipleComponent]
    public class BzSliceConfiguration : MonoBehaviour
    {
        public SliceType SliceType;
        public Material SliceMaterial;
        public bool CreateCap = true;
        public bool SkipIfNotClosed;

        // PORTED_RVA: 0x9599074
        public SliceConfigurationDto GetDto()
        {
            return new SliceConfigurationDto
            {
                SliceType = SliceType,
                SliceMaterial = ((SliceMaterial == null) ? null : SliceMaterial),
                CreateCap = CreateCap,
                SkipIfNotClosed = SkipIfNotClosed
            };
        }

        // PORTED_RVA: 0x959914c
        public static SliceConfigurationDto GetDefault()
        {
            return new SliceConfigurationDto
            {
                SliceType = SliceType.Slice,
                SliceMaterial = null,
                CreateCap = true,
                SkipIfNotClosed = false
            };
        }

        // PORTED_RVA: 0x95991c0
        public BzSliceConfiguration()
        {
        }
    }
}
