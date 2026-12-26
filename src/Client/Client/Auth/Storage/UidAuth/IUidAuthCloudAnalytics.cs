// PORTED_CLASS: Client.Auth.Storage.UidAuth.IUidAuthCloudAnalytics
namespace Client.Auth.Storage.UidAuth
{
    public interface IUidAuthCloudAnalytics
    {
        void TrackCloudGetOutcome(string result);
        void TrackCloudSaveOutcome(string result);
        void TrackCloudDeleteOutcome(string result);
    }
}
