// PORTED_CLASS: Framework.Legacy.Utility.SubConfig.BaseUtilityConfig
using System.Collections.Generic;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Utility.LoggerFilter;
using Framework.Legacy.Utility.LoggerFormatter;
using Framework.Legacy.Utility.LoggerLevel;
using Framework.Legacy.Utility.LoggerNode;
using Framework.Legacy.Utility.PathGenerator;
using Framework.Legacy.Utility.ProfilerFilter;
using Framework.Legacy.Utility.ProfilerFormatter;
using Framework.Legacy.Utility.ProfilerNode;
using Framework.Legacy.Utility.Sink;
using Framework.Legacy.Utility.TimeFormatter;

namespace Framework.Legacy.Utility.SubConfig
{
    public class BaseUtilityConfig : SubConfig
    {
        private readonly IDictionary<string, ILoggerLevel> _levels = new Dictionary<string, ILoggerLevel>
        {
            { "debug", LoggerLevel.LoggerLevel.Debug },
            { "info", LoggerLevel.LoggerLevel.Info },
            { "warning", LoggerLevel.LoggerLevel.Warning },
            { "error", LoggerLevel.LoggerLevel.Error },
            { "fatal", LoggerLevel.LoggerLevel.Fatal },
        };

        // PORTED_RVA: 0x8914d28
        public BaseUtilityConfig()
        {
        }

        // PORTED_RVA: 0x8912dc8
        // PORTED_RVA: 0x891544c
        // PORTED_RVA: 0x89154b4
        // PORTED_RVA: 0x89154bc
        // PORTED_RVA: 0x8915640
        // PORTED_RVA: 0x8915694
        public override void Sink(ITypedDescriptionFactory<ISink> factory)
        {
            factory.Register("composite", reader => new CompositeSink(reader.GetNode("sinks").BuildArray<ISink>()));
            factory.Register("console", reader => new ConsoleSink());
            factory.Register("file", reader => new FileSink(reader.GetNode("path").Build<IPathGenerator>().Generate()));
        }

        // PORTED_RVA: 0x8913130
        // PORTED_RVA: 0x891588c
        public override void PathGenerator(ITypedDescriptionFactory<IPathGenerator> factory)
        {
            factory.Register("", reader => new RegularPathGenerator(reader.AsString()));
        }

        // PORTED_RVA: 0x8913298
        // PORTED_RVA: 0x8915968
        // PORTED_RVA: 0x89159bc
        // PORTED_RVA: 0x8915b40
        // PORTED_RVA: 0x8915dd8
        // PORTED_RVA: 0x8916070
        // PORTED_RVA: 0x89165ec
        public override void Logger(ITypedDescriptionFactory<ILoggerNode> factory)
        {
            factory.Register("empty", reader => new EmptyLoggerNode());
            factory.Register("composite", reader => new CompositeLoggerNode(reader.GetNode("loggers").BuildArray<ILoggerNode>()));
            factory.Register("sink", reader => new SinkLoggerNode(
                reader.GetNode("sink").Build<ISink>(),
                reader.TryGetNode("formatter").Build<ILoggerFormatter>()));
            factory.Register("filter", reader => new FilterLoggerNode(
                reader.GetNode("filter").Build<ILoggerFilter>(),
                reader.GetNode("logger").Build<ILoggerNode>()));
            factory.Register("matching", reader => new MatchingLoggerNode(
                reader.TryGetNode("debug").Build<ILoggerNode>(),
                reader.TryGetNode("info").Build<ILoggerNode>(),
                reader.TryGetNode("warning").Build<ILoggerNode>(),
                reader.TryGetNode("error").Build<ILoggerNode>(),
                reader.TryGetNode("fatal").Build<ILoggerNode>()));
            factory.Register("external", reader => reader.GetNode("id").AsItem<ILoggerNode>("logger_nodes"));
        }

        // PORTED_RVA: 0x89138f4
        // PORTED_RVA: 0x8916750
        public override void LoggerFormatter(ITypedDescriptionFactory<ILoggerFormatter> factory)
        {
            factory.Register("", reader => new SimpleLoggerFormatter(
                reader.AsString("{time} [{level}] ({app_name}:{process}) {source}: {category} - {message}"),
                new TimeFormatter.TimeFormatter("HH:mm:ss.fff")));
        }

        // PORTED_RVA: 0x8913a5c
        // PORTED_RVA: 0x8914ef8
        // PORTED_RVA: 0x89150dc
        // PORTED_RVA: 0x8916894
        // PORTED_RVA: 0x8916a18
        // PORTED_RVA: 0x8916b9c
        // PORTED_RVA: 0x8916d20
        // PORTED_RVA: 0x8916e7c
        public override void LoggerFilter(ITypedDescriptionFactory<ILoggerFilter> factory)
        {
            factory.Register("and", reader => new AndLoggerFilter(reader.GetNode("filters").BuildArray<ILoggerFilter>()));
            factory.Register("or", reader => new OrLoggerFilter(reader.GetNode("filters").BuildArray<ILoggerFilter>()));
            factory.Register("not", reader => new NotLoggerFilter(reader.GetNode("filter").Build<ILoggerFilter>()));
            factory.Register("level_match", reader => new LevelMatchLoggerFilter(_levels[reader.GetNode("level").AsString()]));
            factory.Register("level_range", reader => new LevelRangeLoggerFilter(
                _levels[reader.TryGetNode("min").AsString("debug")],
                _levels[reader.TryGetNode("max").AsString("fatal")]));
            factory.Register("source", reader => new SourceLoggerFilter(reader.GetNode("sources").AsStringList()));
            factory.Register("category", reader => new CategoryLoggerFilter(reader.GetNode("categories").AsStringList()));
        }

        // PORTED_RVA: 0x8914100
        // PORTED_RVA: 0x8916fd8
        // PORTED_RVA: 0x891702c
        // PORTED_RVA: 0x89171b0
        // PORTED_RVA: 0x8917448
        // PORTED_RVA: 0x89176e0
        public override void Profiler(ITypedDescriptionFactory<IProfilerNode> factory)
        {
            factory.Register("empty", reader => new EmptyProfilerNode());
            factory.Register("composite", reader => new CompositeProfilerNode(reader.GetNode("profilers").BuildArray<IProfilerNode>()));
            factory.Register("sink", reader => new SinkProfilerNode(
                reader.GetNode("sink").Build<ISink>(),
                reader.TryGetNode("formatter").Build<IProfilerFormatter>()));
            factory.Register("filter", reader => new FilterProfilerNode(
                reader.GetNode("filter").Build<IProfilerFilter>(),
                reader.GetNode("profiler").Build<IProfilerNode>()));
            factory.Register("external", reader => reader.GetNode("id").AsItem<IProfilerNode>("profiler_nodes"));
        }

        // PORTED_RVA: 0x8914660
        // PORTED_RVA: 0x8917844
        public override void ProfilerFormatter(ITypedDescriptionFactory<IProfilerFormatter> factory)
        {
            factory.Register("", reader => new SimpleProfilerFormatter(
                reader.AsString("{time} [profiler] ({app_name}:{process}) {source}: {category} {label} - {elapsed_time}"),
                new TimeFormatter.TimeFormatter("HH:mm:ss.fff")));
        }

        // PORTED_RVA: 0x89147c8
        // PORTED_RVA: 0x8917988
        // PORTED_RVA: 0x8917b0c
        // PORTED_RVA: 0x8917c90
        // PORTED_RVA: 0x8917e14
        // PORTED_RVA: 0x8917f70
        public override void ProfilerFilter(ITypedDescriptionFactory<IProfilerFilter> factory)
        {
            factory.Register("and", reader => new AndProfilerFilter(reader.GetNode("filters").BuildArray<IProfilerFilter>()));
            factory.Register("or", reader => new OrProfilerFilter(reader.GetNode("filters").BuildArray<IProfilerFilter>()));
            factory.Register("not", reader => new NotProfilerFilter(reader.GetNode("filter").Build<IProfilerFilter>()));
            factory.Register("source", reader => new SourceProfilerFilter(reader.GetNode("sources").AsStringList()));
            factory.Register("category", reader => new CategoryProfilerFilter(reader.GetNode("categories").AsStringList()));
        }
    }
}
