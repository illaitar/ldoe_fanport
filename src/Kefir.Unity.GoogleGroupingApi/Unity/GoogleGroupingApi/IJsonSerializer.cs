// PORTED_CLASS: Unity.GoogleGroupingApi.IJsonSerializer
namespace Unity.GoogleGroupingApi
{
    public interface IJsonSerializer
    {
        T Deserialize<T>(string data);
        string Serialize<T>(T data);
    }
}
