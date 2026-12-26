// PORTED_CLASS: Framework.Legacy.Ecs.EntityContext.EntityContext
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Systems;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Utility.Loggers;
using Framework.Legacy.Utility.Profilers;
using Framework.Metrics.Metrics;

namespace Framework.Legacy.Ecs.EntityContext
{
    public class EntityContext : IEntityContext
    {
        private readonly IProfilers Profiler;
        private readonly ISystems Systems;
        private readonly IMetrics Metrics;

        // PORTED_RVA: 0x88f76ec
        public IFactories Factories { get; }

        // PORTED_RVA: 0x88f76f4
        public IReferences References { get; }

        // PORTED_RVA: 0x88f76fc
        public ILoggers Loggers { get; }

        // PORTED_RVA: 0x88f7704
        public ITimers Timers { get; }

        // PORTED_RVA: 0x88f762c
        public EntityContext(IFactories factories, IReferences references, ILoggers loggers, IProfilers profilers, ITimers timers, ISystems systems, IMetrics metrics)
        {
            Factories = factories;
            References = references;
            Loggers = loggers;
            Profiler = profilers;
            Timers = timers;
            Systems = systems;
            Metrics = metrics;
        }
    }
}
