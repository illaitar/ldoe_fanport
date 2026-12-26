// PORTED_CLASS: BzKovSoft.ObjectSlicer.SliceConfigurationDto
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class SliceConfigurationDto
    {
        public SliceType SliceType;
        public Material SliceMaterial;
        public bool CreateCap = true;
        public bool SkipIfNotClosed;

        // PORTED_RVA: 0x959913c
        public SliceConfigurationDto()
        {
        }
    }
}
