// PORTED_CLASS: LdoeClient.Network.NetworkClientLogger
using Framework.Legacy.Utility.Logger;
using Framework.Legacy.Utility.LoggerLevel;
using LdoeClient.Utils;

namespace LdoeClient.Network
{
    public class NetworkClientLogger : ILogger
    {
        // PORTED_RVA: 0x893d26c
        public void Error(string message)
        {
            ClientLogger.LogError(LogChannel.NET, message);
        }

        // PORTED_RVA: 0x893d274
        public void Warning(string message)
        {
            ClientLogger.LogWarning(LogChannel.NET, message);
        }

        // PORTED_RVA: 0x893d27c
        public void Info(string message)
        {
            ClientLogger.Log(LogChannel.NET, message);
        }

        // PORTED_RVA: 0x893d284
        public void Debug(string message)
        {
            ClientLogger.Log(LogChannel.TRASH, message);
        }

        // PORTED_RVA: 0x893d28c
        public void Warning(string format, params object[] args)
        {
            ClientLogger.LogWarningFormat(LogChannel.NET, format, args);
        }

        // PORTED_RVA: 0x893d294
        public void Info(string format, params object[] args)
        {
            ClientLogger.LogFormat(LogChannel.NET, format, args);
        }

        // PORTED_RVA: 0x893d29c
        public bool IsLogAllowed(ILoggerLevel logLevel)
        {
            return true;
        }

        // PORTED_RVA: 0x893d2a4
        public NetworkClientLogger()
        {
        }
    }
}
