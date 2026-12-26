// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSliceTryResult
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzSliceTryResult
    {
        public bool sliced;
        public Plane plane;
        public BzSlicerTryResultObject[] resultObjects;
        public string rejectMessage;

        // PORTED_RVA: 0x95995ac
        public BzSliceTryResult()
        {
        }
    }
}
