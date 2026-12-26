// PORTED_CLASS: Extensions.DateTimeExtension
using System;
using System.Globalization;

namespace Extensions
{
    public static class DateTimeExtension
    {
        // PORTED_RVA: 0x60993e0
        private static DateTime _origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);

        // PORTED_RVA: 0x6099250
        public static DateTime ConvertFromUnixTimestamp(long ts, long milliseconds = 0L)
        {
            return _origin.AddSeconds(ts).AddMilliseconds(milliseconds);
        }

        // PORTED_RVA: 0x60992fc
        public static double ConvertToUnixTimestamp(DateTime date)
        {
            return (date.ToUniversalTime() - _origin).TotalSeconds;
        }
    }
}
