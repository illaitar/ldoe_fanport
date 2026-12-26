// PORTED_CLASS: Unity.GoogleGroupingApi.IGoogleGroupingApi
namespace Unity.GoogleGroupingApi
{
    public interface IGoogleGroupingApi
    {
        void Clear();
        void SendTag(string data);
        void Start();
        void Stop();
        void Update();
    }
}
