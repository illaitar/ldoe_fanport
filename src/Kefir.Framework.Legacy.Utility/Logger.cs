// PORTED_CLASS: Framework.Legacy.Utility.Logger.ILogger
// PORTED_CLASS: Framework.Legacy.Utility.Logger.Logger
// PORTED_CLASS: Framework.Legacy.Utility.Logger.Custom.ToggleableLogger
using Framework.Legacy.Utility.LoggerContext;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.LoggerLevel;

namespace Framework.Legacy.Utility.Logger
{
    public interface ILogger
    {
        void Error(string message);
        void Warning(string message);
        void Info(string message);
        void Debug(string message);
        void Warning(string format, params object[] args);
        void Info(string format, params object[] args);
        bool IsLogAllowed(ILoggerLevel logLevel);
    }

    public class Logger : ILogger
    {
        private readonly ILoggerContext _context;
        private readonly string _source;
        private readonly string _category;

        // PORTED_RVA: 0x891bd78
        public Logger(ILoggerContext context, string source, string category)
        {
            _context = context;
            _source = source;
            _category = category;
        }

        // PORTED_RVA: 0x891eca8
        public void Error(string message)
        {
            Write(LoggerLevel.LoggerLevel.Error, message);
        }

        // PORTED_RVA: 0x891ef6c
        public void Warning(string message)
        {
            Write(LoggerLevel.LoggerLevel.Warning, message);
        }

        // PORTED_RVA: 0x891efdc
        public void Info(string message)
        {
            Write(LoggerLevel.LoggerLevel.Info, message);
        }

        // PORTED_RVA: 0x891f04c
        public void Debug(string message)
        {
            Write(LoggerLevel.LoggerLevel.Debug, message);
        }

        // PORTED_RVA: 0x891f0bc
        public void Warning(string format, params object[] args)
        {
            Write(LoggerLevel.LoggerLevel.Warning, format, args);
        }

        // PORTED_RVA: 0x891f390
        public void Info(string format, params object[] args)
        {
            Write(LoggerLevel.LoggerLevel.Info, format, args);
        }

        // PORTED_RVA: 0x891f408
        public bool IsLogAllowed(ILoggerLevel logLevel)
        {
            return true;
        }

        // PORTED_RVA: 0x891ed18
        private void Write(ILoggerLevel level, string message)
        {
            if (level.Value < _context.MinLevel.Value)
            {
                return;
            }
            _context.Write(new MessageLoggerEvent(level, _source, _category, message));
        }

        // PORTED_RVA: 0x891f134
        private void Write(ILoggerLevel level, string format, object[] args)
        {
            if (level.Value < _context.MinLevel.Value)
            {
                return;
            }
            _context.Write(new FormatableLoggerEvent(level, _source, _category, format, args));
        }
    }
}

namespace Framework.Legacy.Utility.Logger.Custom
{
    public class ToggleableLogger : ILogger
    {
        private readonly ILoggerContext _context;
        private readonly string _category;
        private readonly ILogger _logger;

        // PORTED_RVA: 0x891bf4c
        public ToggleableLogger(ILoggerContext context, string source, string category)
        {
            _context = context;
            _category = category;
            _logger = new Logger(context, source, category);
        }

        // PORTED_RVA: 0x891f410
        public void Error(string message)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Error))
            {
                _logger.Error(message);
            }
        }

        // PORTED_RVA: 0x891f5c0
        public void Warning(string message)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Warning))
            {
                _logger.Warning(message);
            }
        }

        // PORTED_RVA: 0x891f6c0
        public void Info(string message)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Info))
            {
                _logger.Info(message);
            }
        }

        // PORTED_RVA: 0x891f7c0
        public void Debug(string message)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Debug))
            {
                _logger.Debug(message);
            }
        }

        // PORTED_RVA: 0x891f8c0
        public void Warning(string format, params object[] args)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Warning))
            {
                _logger.Warning(format, args);
            }
        }

        // PORTED_RVA: 0x891f9c8
        public void Info(string format, params object[] args)
        {
            if (IsLogAllowed(LoggerLevel.LoggerLevel.Info))
            {
                _logger.Info(format, args);
            }
        }

        // PORTED_RVA: 0x891f50c
        public bool IsLogAllowed(ILoggerLevel logLevel)
        {
            return _context.IsLogAllowed(_category, logLevel);
        }
    }
}
