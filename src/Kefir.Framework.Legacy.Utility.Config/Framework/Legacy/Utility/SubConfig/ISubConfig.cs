// PORTED_CLASS: Framework.Legacy.Utility.SubConfig.ISubConfig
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
    public interface ISubConfig
    {
        void Sink(ITypedDescriptionFactory<ISink> factory);
        void PathGenerator(ITypedDescriptionFactory<IPathGenerator> factory);
        void Logger(ITypedDescriptionFactory<ILoggerNode> factory);
        void LoggerFormatter(ITypedDescriptionFactory<ILoggerFormatter> factory);
        void LoggerFilter(ITypedDescriptionFactory<ILoggerFilter> factory);
        void Profiler(ITypedDescriptionFactory<IProfilerNode> factory);
        void ProfilerFormatter(ITypedDescriptionFactory<IProfilerFormatter> factory);
        void ProfilerFilter(ITypedDescriptionFactory<IProfilerFilter> factory);
    }
}
