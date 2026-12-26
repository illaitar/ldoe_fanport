// PORTED_CLASS: Unity.GoogleGroupingApi.GoogleGroupingApi
using Assets.com.kefir.unity.google_grouping_api.Runtime.FSM;

namespace Unity.GoogleGroupingApi
{
    public class GoogleGroupingApi : IGoogleGroupingApi
    {
        private StateMachine _stateMachine;

        // PORTED_RVA: 0x8c55510
        public GoogleGroupingApi(IGoogleGroupingApiContext googleGroupingApiContext)
        {
            _stateMachine = new StateMachine(googleGroupingApiContext);
        }

        // PORTED_RVA: 0x8c55588
        public void Start()
        {
            _stateMachine.Start();
        }

        // PORTED_RVA: 0x8c5559c
        public void Stop()
        {
            _stateMachine.Stop();
        }

        // PORTED_RVA: 0x8c555b0
        public void SendTag(string data)
        {
            _stateMachine.Model.EnqueueTag(data);
        }

        // PORTED_RVA: 0x8c555d0
        public void Clear()
        {
            _stateMachine.Model.ClearToken();
        }

        // PORTED_RVA: 0x8c555f0
        public void Update()
        {
            _stateMachine.Update();
        }
    }
}
