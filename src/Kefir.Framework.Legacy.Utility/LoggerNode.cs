// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.ILoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.LoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.CompositeLoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.EmptyLoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.FilterLoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.MatchingLoggerNode
// PORTED_CLASS: Framework.Legacy.Utility.LoggerNode.SinkLoggerNode
using System.Collections.Generic;
using Framework.Legacy.Utility.AppInfo;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.LoggerFilter;
using Framework.Legacy.Utility.LoggerFormatter;
using Framework.Legacy.Utility.ServiceLocator;
using Framework.Legacy.Utility.Sink;

namespace Framework.Legacy.Utility.LoggerNode
{
    public interface ILoggerNode
    {
        void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo);
    }

    public abstract class LoggerNode : ILoggerNode
    {
        // PORTED_RVA: 0x891c02c
        protected LoggerNode()
        {
        }

        public abstract void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo);
    }

    public class CompositeLoggerNode : LoggerNode
    {
        private readonly IEnumerable<ILoggerNode> _loggers;

        // PORTED_RVA: 0x891bffc
        public CompositeLoggerNode(IEnumerable<ILoggerNode> loggers)
        {
            _loggers = loggers;
        }

        // PORTED_RVA: 0x891c034
        public override void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
            foreach (ILoggerNode logger in _loggers)
            {
                logger.Write(services, loggerEvent, appInfo);
            }
        }
    }

    public class EmptyLoggerNode : LoggerNode
    {
        // PORTED_RVA: 0x891c370
        public EmptyLoggerNode()
        {
        }

        // PORTED_RVA: 0x891c36c
        public override void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
        }
    }

    public class FilterLoggerNode : LoggerNode
    {
        private readonly ILoggerFilter _filter;
        private readonly ILoggerNode _logger;

        // PORTED_RVA: 0x891c378
        public FilterLoggerNode(ILoggerFilter filter, ILoggerNode logger)
        {
            _filter = filter;
            _logger = logger;
        }

        // PORTED_RVA: 0x891c3bc
        public override void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
            if (_filter.Check(loggerEvent))
            {
                _logger.Write(services, loggerEvent, appInfo);
            }
        }
    }

    public class MatchingLoggerNode : LoggerNode
    {
        private readonly ILoggerNode[] _loggers = new ILoggerNode[5];

        // PORTED_RVA: 0x891c508
        public MatchingLoggerNode(ILoggerNode debug, ILoggerNode info, ILoggerNode warning, ILoggerNode error, ILoggerNode fatal)
        {
            _loggers[0] = debug;
            _loggers[1] = info;
            _loggers[2] = warning;
            _loggers[3] = error;
            _loggers[4] = fatal;
        }

        // PORTED_RVA: 0x891c6d8
        public override void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
            _loggers[loggerEvent.Level.Value].Write(services, loggerEvent, appInfo);
        }
    }

    public class SinkLoggerNode : LoggerNode
    {
        private readonly ISink _sink;
        private readonly ILoggerFormatter _formatter;

        // PORTED_RVA: 0x891c898
        public SinkLoggerNode(ISink sink, ILoggerFormatter formatter)
        {
            _sink = sink;
            _formatter = formatter;
        }

        // PORTED_RVA: 0x891c8dc
        public override void Write(IServiceLocator services, ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
            _sink.Write(services, _formatter.Format(loggerEvent, appInfo));
        }
    }
}
