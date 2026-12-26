// PORTED_CLASS: Assets.Core.Any.StopwatchUtility.StopWatchExtensions
using System.Diagnostics;

namespace Assets.Core.Any.StopwatchUtility
{
    public static class StopWatchExtensions
    {
        public enum TimeUnit
        {
            Seconds = 0,
            Milliseconds = 1,
            Nanoseconds = 2,
        }

        // PORTED_RVA: 0x533dd58
        public static double ToMetricTime(this Stopwatch stopwatch, TimeUnit unit)
        {
            long frequency = Stopwatch.Frequency;
            long elapsedTicks = stopwatch.ElapsedTicks;
            switch (unit)
            {
                case TimeUnit.Seconds:
                    return (double)elapsedTicks / frequency;
                case TimeUnit.Milliseconds:
                    return (double)elapsedTicks / frequency * 1000.0;
                case TimeUnit.Nanoseconds:
                    return (double)elapsedTicks / frequency * 1000000000.0;
                default:
                    return -1.0;
            }
        }
    }
}
