// PORTED_CLASS: Assets.Core.Manager.ModelViews.ClampInfo
using System;

namespace Assets.Core.Manager.ModelViews
{
    [Serializable]
    public struct ClampInfo
    {
        public MinMaxInfo X;
        public MinMaxInfo Y;

        // PORTED_RVA: 0x58383c8
        public ClampInfo(float xMin, float xMax, float yMin, float yMax)
        {
            X.Min = xMin;
            X.Max = xMax;
            Y.Min = yMin;
            Y.Max = yMax;
        }
    }
}
