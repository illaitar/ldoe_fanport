// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.TestPurchaseBehaviour
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Payment;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class TestPurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<StatesEnum>
    {
        // PORTED_RVA: 0x5815d64
        // PORTED_RVA: 0x5815d6c
        public (bool completed, StatesEnum nextStateId) CompleteData { get; private set; } = (false, StatesEnum.Idle);

        // PORTED_RVA: 0x581279c
        public TestPurchaseBehaviour()
        {
        }

        // PORTED_RVA: 0x5815d74
        public void Start(IContext context, INow now)
        {
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            _ = context.GetPaymentSessionModel();
            _ = context.GameManager.References.ExternalOfferPaymentDescriptions[flowData.OfferPaymentId];
            context.Log("TestPurchase: offer '" + flowData.OfferPaymentId + "'");
            CompleteData = (true, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x5816078
        private void ProcessTestPayment(OfferPaymentDescription offerPaymentDescription, IDictionary<string, string> metadata, IContext context)
        {
            context.Log("TestPurchase: transaction added and used, action '" + offerPaymentDescription.ActionId + "'");
            context.GameManager.TransactionManager.AddTransaction(
                offerPaymentDescription.ActionId,
                Guid.NewGuid().ToString(),
                (long)context.GameManager.TsNow.Now,
                metadata);
            context.Model.OnPurchaseSuccessFinish();
        }

        // PORTED_RVA: 0x58163f0
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x58163f4
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x581640c
        private void Reset()
        {
            CompleteData = (false, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x5816474
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
