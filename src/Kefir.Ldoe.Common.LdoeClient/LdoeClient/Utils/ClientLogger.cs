// PORTED_CLASS: LdoeClient.Utils.ClientLogger
#pragma warning disable 0649

namespace LdoeClient.Utils
{
    public class ClientLogger
    {
        private static ICustomLogger _customLogger;

        // PORTED_RVA: 0x8922430
        public static void LogFormat(string format, params object[] args)
        {
            _customLogger?.LogFormat(format, args);
        }

        // PORTED_RVA: 0x8922510
        public static void Log(object message)
        {
            _customLogger?.Log(message);
        }

        // PORTED_RVA: 0x89225dc
        public static void Log(LogChannel channelName, object message)
        {
            _customLogger?.Log(channelName, message);
        }

        // PORTED_RVA: 0x89226b8
        public static void LogFormat(LogChannel channelName, string format, params object[] args)
        {
            _customLogger?.LogFormat(channelName, format, args);
        }

        // PORTED_RVA: 0x89227a0
        public static void LogWarning(LogChannel channelName, object message)
        {
            _customLogger?.LogWarning(channelName, message);
        }

        // PORTED_RVA: 0x8922880
        public static void LogWarningFormat(string format, params object[] args)
        {
            _customLogger?.LogWarningFormat(format, args);
        }

        // PORTED_RVA: 0x8922960
        public static void LogWarningFormat(LogChannel channelName, string format, params object[] args)
        {
            _customLogger?.LogWarningFormat(channelName, format, args);
        }

        // PORTED_RVA: 0x8922a48
        public static void LogError(LogChannel channelName, object message)
        {
            _customLogger?.LogError(channelName, message);
        }

        // PORTED_RVA: 0x8922b28
        public static void LogErrorFormat(string format, params object[] args)
        {
            _customLogger?.LogErrorFormat(format, args);
        }

        // PORTED_RVA: 0x8922c08
        public static void LogErrorFormat(LogChannel channelName, string format, params object[] args)
        {
            _customLogger?.LogErrorFormat(channelName, format, args);
        }
    }
}
