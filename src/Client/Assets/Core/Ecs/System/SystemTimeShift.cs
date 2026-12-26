// PORTED_CLASS: Assets.Core.Ecs.System.SystemTimeShift
using System;
using System.Threading;

namespace Assets.Core.Ecs.System
{
    public static class SystemTimeShift
    {
        private const double GoldenRatioConjugate = 0.6180339887498949d;
        private static int _counter;

        // PORTED_RVA: 0x5b67728
        public static double Next(double period)
        {
            if (period <= 0.0 || double.IsNaN(period) || double.IsInfinity(period))
            {
                return 0.0;
            }
            double num = (double)Interlocked.Increment(ref _counter) * GoldenRatioConjugate;
            return (num - Math.Floor(num)) * period;
        }
    }
}
