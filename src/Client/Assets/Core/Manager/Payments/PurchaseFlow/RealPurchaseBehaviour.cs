// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.RealPurchaseBehaviour
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class RealPurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<StatesEnum>
    {
        private IContext _context;

        // PORTED_RVA: 0x58142ac
        // PORTED_RVA: 0x58142b4
        public (bool completed, StatesEnum nextStateId) CompleteData { get; private set; } = (false, StatesEnum.Idle);

        // PORTED_RVA: 0x5812728
        public RealPurchaseBehaviour()
        {
        }

        // PORTED_RVA: 0x58142bc
        public void Start(IContext context, INow now)
        {
            _context = context;
            Attach(context);
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            context.Log("ProcessRealPayment offer " + flowData.OfferPaymentDescription.Id);
            if (context.CheatConditionsProvider.ShouldFailAtInitiatePurchase)
            {
                string message = string.Format("Refusing to initiate purchase because failure provider option was {0}", context.CheatConditionsProvider.ShouldFailAtInitiatePurchase);
                context.Log("[CHEATS] ShouldFailAtInitiatePurchase: " + message);
                context.Model.OnError(message, message, "", false, true);
                CompleteData = (true, StatesEnum.Idle);
                return;
            }
            context.StoreSettings.StoreController.PurchaseProduct(flowData.OfferPaymentDescription.StoreProduct);
        }

        // PORTED_RVA: 0x58147e4
        private void Attach(IContext context)
        {
            context.StoreSettings.StoreController.OnPurchaseDeferred += OnPurchaseFinished;
            context.StoreSettings.StoreController.OnPurchasePending += OnPurchaseFinished;
            context.StoreSettings.StoreController.OnPurchaseFailed += OnPurchaseFinished;
            context.KefirOps.HotDeliveredOrderArrived += OnHotDeliveredOrderArrived;
        }

        // PORTED_RVA: 0x5814b54
        private void Detach(IContext context)
        {
            context.StoreSettings.StoreController.OnPurchaseDeferred -= OnPurchaseFinished;
            context.StoreSettings.StoreController.OnPurchasePending -= OnPurchaseFinished;
            context.StoreSettings.StoreController.OnPurchaseFailed -= OnPurchaseFinished;
            context.KefirOps.HotDeliveredOrderArrived -= OnHotDeliveredOrderArrived;
        }

        // PORTED_RVA: 0x5814ec4
        private void OnPurchaseFinished(Order order)
        {
            _context.Log("RealPurchase finished: " + order.GetType().Name);
            CompleteData = (true, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x5814ffc
        private void OnHotDeliveredOrderArrived(IDictionary<string, object> data, Action<int> callback)
        {
            _context.Log("RealPurchase finished: hot delivered order arrived");
            CompleteData = (true, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x58150fc
        // PORTED_RVA: 0x5815244
        // PORTED_RVA: 0x581524c
        // PORTED_RVA: 0x5815464
        // PORTED_RVA: 0x5815d58
        private async void DebugSimulateDisconnect(IContext context)
        {
            context.Log("[DEBUG] DebugSimulateDisconnect: simulating app pause");
            context.GameManager.OnApplicationPause(true);
            await AsyncExtensions.WaitForFrames(5);
            context.Log("[DEBUG] DebugSimulateDisconnect: simulating app unpause, waiting for re-auth");
            context.GameManager.OnApplicationPause(false);
            await AsyncExtensions.WaitForConditionAsync(() => context.GameManager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.IsAuthenticated);
            context.Log("[DEBUG] DebugSimulateDisconnect: re-authenticated");
        }

        // PORTED_RVA: 0x58151a0
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x58151a4
        public IContext Complete(IContext context, INow now)
        {
            Detach(context);
            Reset();
            return context;
        }

        // PORTED_RVA: 0x58151d0
        private void Reset()
        {
            CompleteData = (false, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x5815238
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
