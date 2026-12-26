// PORTED_CLASS: LdoeClient.Utils.IAnalyticsManager
namespace LdoeClient.Utils
{
    public interface IAnalyticsManager
    {
        void SendRequestTrack(string message, string action);
        void SendRequestTrackResult(string message, string action, string result);
        void SendHttpTrack(string message, string action);
        void SendHttpTrackResult(string message, string action, string result);
        void SendTrackResult(string prefix, string message, string action, string result);
        void QuestActivated(string questId);
        void QuestCompleted(string questId);
        void QuestRestarted(string questId);
        void QuestCanceled(string questId);
        void QuestTaskCompleted(string questId, string taskId);
    }
}
