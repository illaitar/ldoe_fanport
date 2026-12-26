// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.ConnectStoreBehaviour
using System.Diagnostics;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class ConnectStoreBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private IContext _context;
        private StoreController _subscribedController;

        // PORTED_RVA: 0x5819320
        // PORTED_RVA: 0x5819328
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.WaitForConnect);

        // PORTED_RVA: 0x5819b20
        public ConnectStoreBehaviour()
        {
        }

        // PORTED_RVA: 0x5819330
        public async void Start(IContext context, INow now)
        {
            _context = context;
            context.Log("ConnectStore: connecting store controller");
            StoreController storeController = context.StoreSettings.StoreController;
            SubscribeToConnectFail(storeController);
            await storeController.Connect().ContinueInMainThread();
            UnsubscribeFromConnectFail();
            FulfillmentStatesEnum nextState = SelectNextState(context.Model.IsConnected, context);
            context.Log(string.Format("ConnectStore: connect finished, isConnected: {0}, next: {1}", context.Model.IsConnected, nextState));
            CompleteData = (true, nextState);
        }

        // PORTED_RVA: 0x58193f0
        private void SubscribeToConnectFail(StoreController controller)
        {
            UnsubscribeFromConnectFail();
            _subscribedController = controller;
            _subscribedController.OnStoreDisconnected += OnStoreDisconnected;
        }

        // PORTED_RVA: 0x58194a0
        private void UnsubscribeFromConnectFail()
        {
            if (_subscribedController == null)
            {
                return;
            }
            _subscribedController.OnStoreDisconnected -= OnStoreDisconnected;
            _subscribedController = null;
        }

        // PORTED_RVA: 0x5819550
        private void OnStoreDisconnected(StoreConnectionFailureDescription description)
        {
            string storeId = _context?.StoreSettings?.Id;
            string message = string.Format("ConnectStore: store '{0}' connection failed: {1} (retryable: {2})", storeId, description.message, description.isRetryable);
            _context?.LogError(message);
            _context?.Model?.CrashlyticsLogError(message, new StackTrace().ToString());
        }

        // PORTED_RVA: 0x5819804
        private FulfillmentStatesEnum SelectNextState(bool isConnected, IContext context)
        {
            if (!isConnected)
            {
                return FulfillmentStatesEnum.WaitForConnect;
            }
            if (context.Model.IsAlternativeStoreAvailable && context.GameManager.ConnectionInfo.StoreReplacementSettings.Enable && !context.Model.IsAlternativeStoreCurrencyDefined())
            {
                return FulfillmentStatesEnum.DefineCurrency;
            }
            return FulfillmentStatesEnum.FetchProducts;
        }

        // PORTED_RVA: 0x5819a88
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x5819a8c
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x5819aa4
        private void Reset()
        {
            UnsubscribeFromConnectFail();
            CompleteData = (false, FulfillmentStatesEnum.WaitForConnect);
        }

        // PORTED_RVA: 0x5819b14
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
