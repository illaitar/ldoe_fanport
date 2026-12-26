// PORTED_CLASS: Unity.GoogleGroupingApi.GroupingApiTokenResponse
namespace Unity.GoogleGroupingApi
{
    public sealed class GroupingApiTokenResponse
    {
        // PORTED_RVA: 0x8c56a3c
        public bool Success { get; }

        // PORTED_RVA: 0x8c56a44
        public int StatusCode { get; }

        // PORTED_RVA: 0x8c56a4c
        public string Body { get; }

        // PORTED_RVA: 0x8c561b4
        public GroupingApiTokenResponse(bool success, int statusCode, string body)
        {
            Success = success;
            StatusCode = statusCode;
            Body = body;
        }

        // PORTED_RVA: 0x8c56a54
        public override string ToString()
        {
            return string.Format("success: {0}, status: {1}, body: '{2}'", Success, StatusCode, Body);
        }
    }
}
