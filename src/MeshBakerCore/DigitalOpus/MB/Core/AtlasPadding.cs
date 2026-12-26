// PORTED_CLASS: DigitalOpus.MB.Core.AtlasPadding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public struct AtlasPadding
    {
        public int topBottom;
        public int leftRight;

        // PORTED_RVA: 0x8d1ba6c
        public AtlasPadding(int p)
        {
            topBottom = p;
            leftRight = p;
        }

        // PORTED_RVA: 0x8d1ba74
        public AtlasPadding(int px, int py)
        {
            topBottom = py;
            leftRight = px;
        }
    }
}
