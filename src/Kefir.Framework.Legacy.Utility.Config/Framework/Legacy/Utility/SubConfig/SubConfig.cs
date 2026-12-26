// PORTED_CLASS: Framework.Legacy.Utility.SubConfig.SubConfig
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Utility.LoggerFilter;
using Framework.Legacy.Utility.LoggerFormatter;
using Framework.Legacy.Utility.LoggerNode;
using Framework.Legacy.Utility.PathGenerator;
using Framework.Legacy.Utility.ProfilerFilter;
using Framework.Legacy.Utility.ProfilerFormatter;
using Framework.Legacy.Utility.ProfilerNode;
using Framework.Legacy.Utility.Sink;

namespace Framework.Legacy.Utility.SubConfig
{
    public abstract class SubConfig : ISubConfig
    {
        // PORTED_RVA: 0x8914ef0
        protected SubConfig()
        {
        }

        // PORTED_RVA: 0x89180cc
        public virtual void Sink(ITypedDescriptionFactory<ISink> factory)
        {
        }

        // PORTED_RVA: 0x89180d0
        public virtual void PathGenerator(ITypedDescriptionFactory<IPathGenerator> factory)
        {
        }

        // PORTED_RVA: 0x89180d4
        public virtual void Logger(ITypedDescriptionFactory<ILoggerNode> factory)
        {
        }

        // PORTED_RVA: 0x89180d8
        public virtual void LoggerFormatter(ITypedDescriptionFactory<ILoggerFormatter> factory)
        {
        }

        // PORTED_RVA: 0x89180dc
        public virtual void LoggerFilter(ITypedDescriptionFactory<ILoggerFilter> factory)
        {
        }

        // PORTED_RVA: 0x89180e0
        public virtual void Profiler(ITypedDescriptionFactory<IProfilerNode> factory)
        {
        }

        // PORTED_RVA: 0x89180e4
        public virtual void ProfilerFormatter(ITypedDescriptionFactory<IProfilerFormatter> factory)
        {
        }

        // PORTED_RVA: 0x89180e8
        public virtual void ProfilerFilter(ITypedDescriptionFactory<IProfilerFilter> factory)
        {
        }
    }
}
