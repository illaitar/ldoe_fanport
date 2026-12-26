// PORTED_CLASS: LdoeClient.Utils.ICustomLogger
namespace LdoeClient.Utils
{
    public interface ICustomLogger
    {
        void Log(LogChannel channelName, object msg);
        void Log(object msg);
        void LogFormat(LogChannel channelName, string format, params object[] args);
        void LogFormat(string format, params object[] args);
        void LogWarning(LogChannel channelName, object msg);
        void LogWarningFormat(LogChannel channelName, string format, params object[] args);
        void LogWarningFormat(string format, params object[] args);
        void LogError(LogChannel channelName, object msg);
        void LogErrorFormat(LogChannel channelName, string format, params object[] args);
        void LogErrorFormat(string format, params object[] args);
    }
}
