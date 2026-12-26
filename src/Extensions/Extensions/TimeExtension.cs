// PORTED_CLASS: Extensions.TimeExtension
using System;

namespace Extensions
{
    public static class TimeExtension
    {
        // PORTED_RVA: 0x60b612c
        public static long TotalSeconds(this DateTime dateTime)
        {
            return (long)(dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }

        // PORTED_RVA: 0x60b6210
        public static long TotalMilliSeconds(this DateTime dateTime)
        {
            return (long)(dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        }
    }
}
