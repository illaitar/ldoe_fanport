// PORTED_CLASS: Framework.Metrics.Metric.EmptyCounter
// PORTED_CLASS: Framework.Metrics.Metric.EmptyGauge
// PORTED_CLASS: Framework.Metrics.Metric.EmptyHistogram
// PORTED_CLASS: Framework.Metrics.Metric.EmptySummary
// PORTED_CLASS: Framework.Metrics.Metrics.EmptyMetrics
namespace Framework.Metrics.Metric
{
    public interface ICounter { }
    public interface IGauge { }
    public interface IHistogram { }
    public interface ISummary { }

    public class EmptyCounter : ICounter
    {
        // PORTED_RVA: 0x88b16a4
        public EmptyCounter() { }
    }

    public class EmptyGauge : IGauge
    {
        // PORTED_RVA: 0x88b16ac
        public EmptyGauge() { }
    }

    public class EmptyHistogram : IHistogram
    {
        // PORTED_RVA: 0x88b16b4
        public EmptyHistogram() { }
    }

    public class EmptySummary : ISummary
    {
        // PORTED_RVA: 0x88b16bc
        public EmptySummary() { }
    }
}

namespace Framework.Metrics.Metrics
{
    using Framework.Metrics.Metric;

    public interface IMetrics { }

    public class EmptyMetrics : IMetrics
    {
        private static readonly ICounter _counter;
        private static readonly IGauge _gauge;
        private static readonly IHistogram _histogram;
        private static readonly ISummary _summary;

        // PORTED_RVA: 0x88b15ac
        static EmptyMetrics()
        {
            _counter = new EmptyCounter();
            _gauge = new EmptyGauge();
            _histogram = new EmptyHistogram();
            _summary = new EmptySummary();
        }

        // PORTED_RVA: 0x88b169c
        public EmptyMetrics() { }
    }
}
