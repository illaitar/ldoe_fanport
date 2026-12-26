// PORTED_CLASS: Framework.Legacy.Utility.Config.UtilityConfig
using System.Collections.Generic;
using Framework.Legacy.Core.Config;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Utility.LoggerDescription;
using Framework.Legacy.Utility.LoggerFilter;
using Framework.Legacy.Utility.LoggerFormatter;
using Framework.Legacy.Utility.LoggerLevel;
using Framework.Legacy.Utility.LoggerNode;
using Framework.Legacy.Utility.PathGenerator;
using Framework.Legacy.Utility.ProfilerDescription;
using Framework.Legacy.Utility.ProfilerFilter;
using Framework.Legacy.Utility.ProfilerFormatter;
using Framework.Legacy.Utility.ProfilerNode;
using Framework.Legacy.Utility.Sink;
using Framework.Legacy.Utility.SubConfig;

namespace Framework.Legacy.Utility.Config
{
    public class UtilityConfig : CompositeConfig<ISubConfig>
    {
        private readonly IDictionary<string, ILoggerLevel> _levels = new Dictionary<string, ILoggerLevel>
        {
            { "debug", LoggerLevel.LoggerLevel.Debug },
            { "info", LoggerLevel.LoggerLevel.Info },
            { "warning", LoggerLevel.LoggerLevel.Warning },
            { "error", LoggerLevel.LoggerLevel.Error },
            { "fatal", LoggerLevel.LoggerLevel.Fatal },
            { "none", LoggerLevel.LoggerLevel.None },
        };

        // PORTED_RVA: 0x89180ec
        public UtilityConfig(IEnumerable<ISubConfig> configs)
            : base(configs)
        {
        }

        // PORTED_RVA: 0x8918308
        // PORTED_RVA: 0x891a570
        // PORTED_RVA: 0x891a860
        // PORTED_RVA: 0x891a8c8
        // PORTED_RVA: 0x891a8d0
        public override void Factory(IRegisterFactories factories)
        {
            factories.Register(new DescriptionFactory<ILoggerDescription>(reader => new LoggerDescription.LoggerDescription(
                _levels[reader.GetNode("min_level").AsString()],
                reader.GetNode("logger").Build<ILoggerNode>())));

            factories.Register(new DescriptionFactory<IProfilerDescription>(reader => new ProfilerDescription.ProfilerDescription(
                reader.GetNode("is_enabled").AsBool(),
                reader.GetNode("profiler").Build<IProfilerNode>())));

            TypedDescriptionFactory<ISink> sinkFactory = new TypedDescriptionFactory<ISink>();
            factories.Register(sinkFactory);
            Sink(sinkFactory);

            TypedDescriptionFactory<IPathGenerator> pathGeneratorFactory = new TypedDescriptionFactory<IPathGenerator>();
            factories.Register(pathGeneratorFactory);
            PathGenerator(pathGeneratorFactory);

            TypedDescriptionFactory<ILoggerNode> loggerFactory = new TypedDescriptionFactory<ILoggerNode>();
            factories.Register(loggerFactory);
            Logger(loggerFactory);

            TypedDescriptionFactory<ILoggerFormatter> loggerFormatterFactory = new TypedDescriptionFactory<ILoggerFormatter>();
            factories.Register(loggerFormatterFactory);
            LoggerFormatter(loggerFormatterFactory);

            TypedDescriptionFactory<ILoggerFilter> loggerFilterFactory = new TypedDescriptionFactory<ILoggerFilter>();
            factories.Register(loggerFilterFactory);
            LoggerFilter(loggerFilterFactory);

            TypedDescriptionFactory<IProfilerNode> profilerFactory = new TypedDescriptionFactory<IProfilerNode>();
            factories.Register(profilerFactory);
            Profiler(profilerFactory);

            TypedDescriptionFactory<IProfilerFormatter> profilerFormatterFactory = new TypedDescriptionFactory<IProfilerFormatter>();
            factories.Register(profilerFormatterFactory);
            ProfilerFormatter(profilerFormatterFactory);

            TypedDescriptionFactory<IProfilerFilter> profilerFilterFactory = new TypedDescriptionFactory<IProfilerFilter>();
            factories.Register(profilerFilterFactory);
            ProfilerFilter(profilerFilterFactory);
        }

        // PORTED_RVA: 0x8918c54
        private void Sink(ITypedDescriptionFactory<ISink> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Sink(factory);
            }
        }

        // PORTED_RVA: 0x8918f74
        private void PathGenerator(ITypedDescriptionFactory<IPathGenerator> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.PathGenerator(factory);
            }
        }

        // PORTED_RVA: 0x8919298
        private void Logger(ITypedDescriptionFactory<ILoggerNode> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Logger(factory);
            }
        }

        // PORTED_RVA: 0x89195bc
        private void LoggerFormatter(ITypedDescriptionFactory<ILoggerFormatter> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.LoggerFormatter(factory);
            }
        }

        // PORTED_RVA: 0x89198e0
        private void LoggerFilter(ITypedDescriptionFactory<ILoggerFilter> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.LoggerFilter(factory);
            }
        }

        // PORTED_RVA: 0x8919c04
        private void Profiler(ITypedDescriptionFactory<IProfilerNode> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Profiler(factory);
            }
        }

        // PORTED_RVA: 0x8919f28
        private void ProfilerFormatter(ITypedDescriptionFactory<IProfilerFormatter> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.ProfilerFormatter(factory);
            }
        }

        // PORTED_RVA: 0x891a24c
        private void ProfilerFilter(ITypedDescriptionFactory<IProfilerFilter> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.ProfilerFilter(factory);
            }
        }
    }
}
