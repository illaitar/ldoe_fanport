// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.PurchaseClient
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager.Payments.Fulfillment;
using Assets.Core.Manager.Payments.Products;
using Client.Manager.Logging;
using Models.BehaviourStateMachine;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class PurchaseClient
    {
        private readonly IContext _context;
        private readonly StateMachine<StatesEnum, IContext> _stateMachine;
        private readonly PaymentsStaleStateReporter<StatesEnum> _staleStateReporter;

        // PORTED_RVA: 0x581148c
        public StatesEnum CurrentStateId => _stateMachine.CurrentStateId;

        // PORTED_RVA: 0x58114dc
        // PORTED_RVA: 0x58116f4
        // PORTED_RVA: 0x581416c
        public PurchaseClient(IContext context)
        {
            _context = context;
            _stateMachine = CreateStateMachine(context);
            _staleStateReporter = new PaymentsStaleStateReporter<StatesEnum>(
                context,
                _stateMachine.CurrentStateId,
                new HashSet<StatesEnum> { StatesEnum.Idle },
                "PurchaseFlow",
                state => state == StatesEnum.Idle && context.Model.GetPurchaseFlowData()?.IsReadyToStart() == true);
        }

        // PORTED_RVA: 0x58116fc
        // PORTED_RVA: 0x5812f60
        // PORTED_RVA: 0x58132c4
        // PORTED_RVA: 0x581349c
        // PORTED_RVA: 0x5813674
        // PORTED_RVA: 0x581384c
        // PORTED_RVA: 0x5813a24
        // PORTED_RVA: 0x5813a8c
        // PORTED_RVA: 0x5813a94
        // PORTED_RVA: 0x5813bd0
        // PORTED_RVA: 0x5813c9c
        // PORTED_RVA: 0x5813d70
        // PORTED_RVA: 0x5813e44
        // PORTED_RVA: 0x5813f10
        // PORTED_RVA: 0x5813fe4
        // PORTED_RVA: 0x58140a8
        private StateMachine<StatesEnum, IContext> CreateStateMachine(IContext context)
        {
            var logger = new global::Framework.Legacy.Utility.Logger.Logger(new UnityLoggerContext(), "Payments", "PurchaseFlow");
            StateMachine<StatesEnum, IContext> stateMachine = new StateMachine<StatesEnum, IContext>("PurchaseFlow", logger);

            stateMachine.AddState(StatesEnum.Idle)
                .AddStartAction(() =>
                {
                    PurchaseFlowData flowData = _context.Model.GetPurchaseFlowData();
                    string offerPaymentId = string.Empty;
                    string orderId = string.Empty;
                    if (flowData != null)
                    {
                        offerPaymentId = flowData.OfferPaymentId ?? string.Empty;
                        (bool hasUnconsumed, IPurchasedProduct product) = _context.Model.PurchasedProductsCollection.HasUnconsumedOrder(flowData.OfferPaymentDescription.StoreProduct);
                        if (hasUnconsumed)
                        {
                            orderId = product.OrderId;
                        }
                    }
                    _context.SendPurchaseFlowAnalytics("purchase_flow_idle", string.Empty, orderId, offerPaymentId);
                })
                .AddBehaviour(new IdleBehaviour())
                .AddCondition(StatesEnum.Check, (state, ctx) => state.GetBehaviour<IdleBehaviour>().IsCompleted(ctx, ctx.Now));

            stateMachine.AddState(StatesEnum.Check)
                .AddStartAction(() =>
                {
                    PurchaseFlowData flowData = _context.Model.GetPurchaseFlowData();
                    _context.SendPurchaseFlowAnalytics("purchase_flow_check", flowData.OfferPaymentDescription.StoreProduct, string.Empty, flowData.OfferPaymentId);
                })
                .AddBehaviour(new CheckBehaviour())
                .AddCondition(StatesEnum.Idle, (state, ctx) => state.GetBehaviour<CheckBehaviour>().CompleteData == (true, StatesEnum.Idle))
                .AddCondition(StatesEnum.Intent, (state, ctx) => state.GetBehaviour<CheckBehaviour>().CompleteData == (true, StatesEnum.Intent))
                .AddCondition(StatesEnum.TestPurchase, (state, ctx) => state.GetBehaviour<CheckBehaviour>().CompleteData == (true, StatesEnum.TestPurchase));

            stateMachine.AddState(StatesEnum.Intent)
                .AddStartAction(() =>
                {
                    PurchaseFlowData flowData = _context.Model.GetPurchaseFlowData();
                    _context.SendPurchaseFlowAnalytics("purchase_flow_intent", flowData.OfferPaymentDescription.StoreProduct, string.Empty, flowData.OfferPaymentId);
                })
                .AddBehaviour(new IntentBehaviour())
                .AddCondition(StatesEnum.Idle, (state, ctx) => state.GetBehaviour<IntentBehaviour>().CompleteData == (true, StatesEnum.Idle))
                .AddCondition(StatesEnum.RealPurchase, (state, ctx) => state.GetBehaviour<IntentBehaviour>().CompleteData == (true, StatesEnum.RealPurchase));

            stateMachine.AddState(StatesEnum.RealPurchase)
                .AddStartAction(() =>
                {
                    PurchaseFlowData flowData = _context.Model.GetPurchaseFlowData();
                    _context.SendPurchaseFlowAnalytics("purchase_flow_real_purchase", flowData.OfferPaymentDescription.StoreProduct, string.Empty, flowData.OfferPaymentId);
                })
                .AddBehaviour(new RealPurchaseBehaviour())
                .AddCondition(StatesEnum.Idle, (state, ctx) => state.GetBehaviour<RealPurchaseBehaviour>().CompleteData.completed);

            stateMachine.AddState(StatesEnum.TestPurchase)
                .AddStartAction(() =>
                {
                    PurchaseFlowData flowData = _context.Model.GetPurchaseFlowData();
                    _context.SendPurchaseFlowAnalytics("purchase_flow_test_purchase", flowData.OfferPaymentDescription.StoreProduct, string.Empty, flowData.OfferPaymentId);
                })
                .AddBehaviour(new TestPurchaseBehaviour())
                .AddCondition(StatesEnum.Idle, (state, ctx) => state.GetBehaviour<TestPurchaseBehaviour>().CompleteData.completed);

            stateMachine.SetInitialState(StatesEnum.Idle, context, context.GameManager.SyncGameManager.UserNow);
            return stateMachine;
        }

        // PORTED_RVA: 0x5812810
        public void Purchase(string offerPaymentId, Action complete, Action<string> fail)
        {
            GameManager gameManager = _context.GameManager;
            OfferPaymentDescription offerPaymentDescription = gameManager.References.ExternalOfferPaymentDescriptions[offerPaymentId];
            _context.Log(string.Concat(new string[]
            {
                "Purchase requested: offer '",
                offerPaymentId,
                "', product '",
                offerPaymentDescription.StoreProduct,
                "'"
            }));
            PurchaseFlowData flowData = new PurchaseFlowData(offerPaymentId, offerPaymentDescription, complete, fail);
            _context.Model.RegisterPurchaseFlowData(flowData);
            gameManager.AnalyticsManager.CustomTrack(true, true, "market_2", "buy_clicked", offerPaymentDescription.ActionId, 1, "", null);
        }

        // PORTED_RVA: 0x5812bc8
        public void RegisterOpsPurchase(string productId, string receipt, string signature, string transactionId)
        {
            CartOps cart = new CartOps();
            OpsOrderInfo orderInfo = new OpsOrderInfo(productId, receipt, signature, transactionId);
            PendingOrder pendingOrder = new PendingOrder(cart, orderInfo);
            _context.Model.OnOpsPurchasePending(pendingOrder);
        }

        // PORTED_RVA: 0x5812e18
        public void Update()
        {
            _stateMachine.Update(_context, _context.GameManager.SyncGameManager.UserNow);
            _staleStateReporter.Update(_stateMachine.CurrentStateId, Time.deltaTime);
        }
    }
}
