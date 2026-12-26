// PORTED_CLASS: Assets.Core.Models.TsNow.TsNowExtensions
using System;
using Extensions;

namespace Assets.Core.Models.TsNow
{
    public static class TsNowExtensions
    {
        // PORTED_RVA: 0x5b80558
        public static DateTime ToUtcDateTime(this ITsNow tsNow)
        {
            return DateTimeExtension.ConvertFromUnixTimestamp((long)tsNow.Now);
        }

        // PORTED_RVA: 0x5b80648
        public static DateTime ToLocalDateTime(this ITsNow tsNow)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(tsNow.ToUtcDateTime(), TimeZoneInfo.Local);
        }
    }
}
