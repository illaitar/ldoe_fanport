// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.RequestAccessGrantState
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class RequestAccessGrantState : State
    {
        private bool _waitingForSignIn;

        // PORTED_RVA: 0x8c54390
        public override string Id => "RequestAccessGrantState";

        // PORTED_RVA: 0x8c543d0
        public RequestAccessGrantState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c543d4
        protected override void OnStart()
        {
            bool isLoggedIntoGoogleSdk = _model.IsLoggedIntoGoogleSdk();
            _model.Log(string.Format("RequestAccessGrantState Start, isLoggedIntoGoogleSdk: {0}", isLoggedIntoGoogleSdk));
            if (isLoggedIntoGoogleSdk)
            {
                _model.RequestAccessGrant();
            }
            else
            {
                _waitingForSignIn = true;
                _model.SignedIntoGoogleSdk += OnSignedIntoGoogleSdk;
            }
        }

        // PORTED_RVA: 0x8c544e8
        protected override void OnStop()
        {
            StopWaitingForSignIn();
        }

        // PORTED_RVA: 0x8c54588
        protected override void OnUpdate()
        {
            if (_waitingForSignIn)
            {
                return;
            }

            (bool isComplete, string accessGrant) = _model.GetAccessGrantData();
            if (!isComplete)
            {
                return;
            }

            _model.Log("RequestAccessGrantState complete, accessGrant: " + accessGrant);
            if (string.IsNullOrEmpty(accessGrant))
            {
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateScheduleRetryRequestTokenState());
            }
            else
            {
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateRequestGroupingApiTokenState());
            }
        }

        // PORTED_RVA: 0x8c54714
        private void OnSignedIntoGoogleSdk()
        {
            _model.Log("RequestAccessGrantState signed into Google SDK");
            StopWaitingForSignIn();
            _model.RequestAccessGrant();
        }

        // PORTED_RVA: 0x8c544ec
        private void StopWaitingForSignIn()
        {
            if (!_waitingForSignIn)
            {
                return;
            }

            _waitingForSignIn = false;
            _model.SignedIntoGoogleSdk -= OnSignedIntoGoogleSdk;
        }
    }
}
