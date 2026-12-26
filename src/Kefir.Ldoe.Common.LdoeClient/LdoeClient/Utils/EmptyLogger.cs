// PORTED_CLASS: LdoeClient.Utils.EmptyLogger
using Framework.Legacy.Utility.Logger;
using Framework.Legacy.Utility.LoggerLevel;

namespace LdoeClient.Utils
{
    public class EmptyLogger : ILogger
    {
        // PORTED_RVA: 0x8922cf0
        public void Error(string message)
        {
        }

        // PORTED_RVA: 0x8922cf4
        public void Warning(string message)
        {
        }

        // PORTED_RVA: 0x8922cf8
        public void Info(string message)
        {
        }

        // PORTED_RVA: 0x8922cfc
        public void Debug(string message)
        {
        }

        // PORTED_RVA: 0x8922d00
        public void Warning(string format, params object[] args)
        {
        }

        // PORTED_RVA: 0x8922d04
        public void Info(string format, params object[] args)
        {
        }

        // PORTED_RVA: 0x8922d08
        public bool IsLogAllowed(ILoggerLevel logLevel)
        {
            return false;
        }

        // PORTED_RVA: 0x8922d10
        public EmptyLogger()
        {
        }
    }
}
