// PORTED_CLASS: Framework.Legacy.Utility.LoggerContext.ILoggerContext
// PORTED_CLASS: Framework.Legacy.Utility.LoggerContext.LoggerContext
// PORTED_CLASS: Framework.Legacy.Utility.LoggerContext.Custom.IAllowedLoggerLevels
// PORTED_CLASS: Framework.Legacy.Utility.LoggerContext.Custom.AlwaysAllowedLoggerLevels
using Framework.Legacy.Utility.AppInfo;
using Framework.Legacy.Utility.LoggerContext.Custom;
using Framework.Legacy.Utility.LoggerDescription;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.LoggerLevel;
using Framework.Legacy.Utility.ServiceLocator;

namespace Framework.Legacy.Utility.LoggerContext
{
    public interface ILoggerContext
    {
        ILoggerLevel MinLevel { get; }
        void Write(ILoggerEvent loggerEvent);
        bool IsLogAllowed(string loggerCategory, ILoggerLevel logLevel);
    }

    public class LoggerContext : ILoggerContext
    {
        private readonly IServiceLocator _services;
        private readonly ILoggerDescription _description;
        private readonly IAppInfo _appInfo;
        private readonly IAllowedLoggerLevels _allowedLoggerLevels;

        public ILoggerLevel MinLevel
        {
            // PORTED_RVA: 0x891e994
            get => _description.MinLevel;
        }

        // PORTED_RVA: 0x891ea34
        public LoggerContext(IServiceLocator services, ILoggerDescription description, IAppInfo appInfo, IAllowedLoggerLevels allowedLoggerLevels)
        {
            _services = services;
            _description = description;
            _appInfo = appInfo;
            _allowedLoggerLevels = allowedLoggerLevels;
        }

        // PORTED_RVA: 0x891eaa8
        public void Write(ILoggerEvent loggerEvent)
        {
            _description.Node.Write(_services, loggerEvent, _appInfo);
        }

        // PORTED_RVA: 0x891ebe0
        public bool IsLogAllowed(string loggerCategory, ILoggerLevel logLevel)
        {
            return _allowedLoggerLevels.IsLogAllowed(loggerCategory, logLevel);
        }
    }
}

namespace Framework.Legacy.Utility.LoggerContext.Custom
{
    public interface IAllowedLoggerLevels
    {
        bool IsLogAllowed(string loggerCategory, ILoggerLevel logLevel);
    }

    public class AlwaysAllowedLoggerLevels : IAllowedLoggerLevels
    {
        // PORTED_RVA: 0x891eca0
        public AlwaysAllowedLoggerLevels()
        {
        }

        // PORTED_RVA: 0x891ec98
        public bool IsLogAllowed(string loggerCategory, ILoggerLevel logLevel)
        {
            return true;
        }
    }
}
