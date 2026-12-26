// PORTED_CLASS: Client.Manager.Logging.UnityLoggerContext
using Framework.Legacy.Utility.LoggerContext;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.LoggerLevel;

namespace Client.Manager.Logging
{
    public class UnityLoggerContext : ILoggerContext
    {
        // PORTED_RVA: 0x4ea91f8
        public ILoggerLevel MinLevel => LoggerLevel.Info;

        // PORTED_RVA: 0x4ea9250
        public bool IsLogAllowed(string loggerCategory, ILoggerLevel logLevel)
        {
            return false;
        }

        // PORTED_RVA: 0x4ea9258
        public void Write(ILoggerEvent loggerEvent)
        {
        }

        // PORTED_RVA: 0x4ea925c
        public UnityLoggerContext()
        {
        }
    }
}
