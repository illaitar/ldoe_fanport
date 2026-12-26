// PORTED_CLASS: Unity.SB2420Texas.Mock.MockImplementer
using UnityEngine;

namespace Unity.SB2420Texas.Mock
{
    public class MockImplementer : IPlatformImplementer
    {
        private IConsentData _data;

        // PORTED_RVA: 0x8c5a638
        public MockImplementer()
        {
        }

        // PORTED_RVA: 0x8c5bb58
        public void RequestConsent()
        {
            Log("RequestConsent");
        }

        // PORTED_RVA: 0x8c5bc24
        public RequestStateEnum GetRequestState()
        {
            return _data != null ? RequestStateEnum.Success : RequestStateEnum.InProcess;
        }

        // PORTED_RVA: 0x8c5bc38
        public IConsentData GetConsentData()
        {
            return _data;
        }

        // PORTED_RVA: 0x8c5bc40
        public void RequestTestConsent(IConsentData data)
        {
            _data = data;
        }

        // PORTED_RVA: 0x8c5bb98
        private void Log(string text)
        {
            Debug.Log("[SB2420Texas] FakeGoogleImplementer, " + text);
        }
    }
}
