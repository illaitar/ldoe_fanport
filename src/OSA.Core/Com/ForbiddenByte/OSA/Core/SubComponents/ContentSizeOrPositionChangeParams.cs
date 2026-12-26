// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.ContentSizeOrPositionChangeParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    internal struct ContentSizeOrPositionChangeParams
    {
        public bool cancelSnappingIfAny;
        public bool fireScrollPositionChangedEvent;
        public bool keepVelocity;
        public bool allowOutsideBounds;
        public bool contentEndEdgeStationary;
        internal global::System.Nullable<double> contentInsetOverride;
        public global::Com.ForbiddenByte.OSA.Core.SubComponents.ComputeVisibilityParams computeVisibilityParams;
    }
}
