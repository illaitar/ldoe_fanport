// PORTED_CLASS: Assets.Core.Manager.LoadStepEndpointAnalyticsSender
using UnityEngine.Networking;

namespace Assets.Core.Manager
{
    public class LoadStepEndpointAnalyticsSender : IEndpointAnalyticsSender
    {
        private const string _loadStepAnalyticsUrl = "https://ldoe-analytics.kefirgames.ru/load_steps";

        // PORTED_RVA: 0x5787c80
        public void SendEvent(byte[] eventToSend)
        {
            UnityWebRequest request = new UnityWebRequest(_loadStepAnalyticsUrl, "POST");
            request.uploadHandler = new UploadHandlerRaw(eventToSend);
            request.SetRequestHeader("Content-Type", "application/json");
            request.SendWebRequest();
        }

        // PORTED_RVA: 0x5787d9c
        public LoadStepEndpointAnalyticsSender()
        {
        }
    }
}
