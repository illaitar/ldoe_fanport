// PORTED_CLASS: Assets.Core.Manager.GroupingApi.JsonSerializer
namespace Assets.Core.Manager.GroupingApi
{
    public class JsonSerializer : global::Unity.GoogleGroupingApi.IJsonSerializer
    {
        // PORTED_RVA: 0x670b6e0
        public string Serialize<T>(T data)
        {
            return global::fastJSON.JSON.ToJSON(data);
        }

        // PORTED_RVA: 0x670b5d8
        public T Deserialize<T>(string data)
        {
            return (T)global::fastJSON.JSON.Parse(data);
        }

        // PORTED_RVA: 0x5865964
        public JsonSerializer()
        {
        }
    }
}
