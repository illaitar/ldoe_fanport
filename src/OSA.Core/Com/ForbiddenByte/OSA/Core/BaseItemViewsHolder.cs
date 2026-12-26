// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.BaseItemViewsHolder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core
{
    public class BaseItemViewsHolder : AbstractViewsHolder
    {
        public int itemIndexInView;

        // PORTED_RVA: 0x902b494
        public override string ToString()
        {
            return itemIndexInView.ToString() + "R" + ItemIndex.ToString();
        }

        // PORTED_RVA: 0x902b524
        public virtual void ShiftIndexInView(int shift, int modulo)
        {
            int prev = itemIndexInView;
            itemIndexInView += shift;
            if (itemIndexInView >= modulo)
                throw new OSAException("BaseItemViewsHolder.ShiftIndex: (itemIndexInView=" + prev + ")+(shift=" + shift + ") >= (modulo=" + modulo + ")");
            if (itemIndexInView < 0)
                throw new OSAException("BaseItemViewsHolder.ShiftIndex: (itemIndexInView=" + prev + ")+(shift=" + shift + ") < 0");
        }

        // PORTED_RVA: 0x902b72c
        public BaseItemViewsHolder()
        {
        }
    }
}
