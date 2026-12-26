// PORTED_CLASS: Models.HidingUtils.HidingUtils
namespace Models.HidingUtils
{
    public class HidingUtils : IHidingUtils
    {
        // PORTED_RVA: 0x8c13640
        public HidingUtils()
        {
        }

        // PORTED_RVA: 0x8c13608
        public bool IsHidden(long now, bool targetIsInsideHideZone, long targetHidingBlockOverTs)
        {
            return targetIsInsideHideZone && targetHidingBlockOverTs <= now;
        }

        // PORTED_RVA: 0x8c13618
        public bool IsVisible(long now, bool sourceIsInsideHideZone, byte sourceHidingZoneGroupIndex, bool targetIsInsideHideZone, byte targetHidingZoneGroupIndex, long targetHidingBlockOverTs)
        {
            if (targetHidingBlockOverTs > now)
            {
                return true;
            }
            if (!targetIsInsideHideZone)
            {
                return true;
            }
            return sourceIsInsideHideZone && sourceHidingZoneGroupIndex == targetHidingZoneGroupIndex;
        }
    }
}
