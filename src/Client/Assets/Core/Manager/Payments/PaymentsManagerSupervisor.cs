// PORTED_CLASS: Assets.Core.Manager.Payments.PaymentsManagerSupervisor
using System;
using System.Collections.Generic;
using Assets.Core.Manager.IAPManagers.OPS;
using Assets.Core.Manager.Payments.Fulfillment;
using Assets.Core.Manager.Payments.PurchaseFlow;
using Client.Auth.Payments;
using Client.Manager.Logging;
using Client.Manager.Payments.Fulfillment;
using Models.BehaviourStateMachine;
using UnityEngine;

namespace Assets.Core.Manager.Payments
{
    public class PaymentsManagerSupervisor
    {
        private GameManager _manager;
        private KefirOPS _kefirOps;
        private StateMachine<FulfillmentStatesEnum, IContext> _fulfillmentStateMachine;
        private PurchaseClient _purchaseClient;
        private PaymentsStaleStateReporter<FulfillmentStatesEnum> _staleStateReporter;
        private float _heartbeatTimer;
        private bool _fetchPurchasesOnResume;
        private IContext _context;

        // PORTED_RVA: 0x5803a30
        public IContext Context => _context;

        // PORTED_RVA: 0x5803a38
        public PaymentsManagerSupervisor(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5803a68
        public void Initialize(IOpsTokenProvider opsToken)
        {
            _kefirOps = new KefirOPS(this, _manager, _manager.ConnectionInfo.OpsUrls, opsToken);
            _context = new Context(_manager, _kefirOps);
            _kefirOps.Initialize();
            _context.Model.SetIsInitialized(false, false);
            _purchaseClient = new PurchaseClient(_context);
            _fulfillmentStateMachine = CreateStateMachine(_context);
            _fulfillmentStateMachine.SetInitialState(FulfillmentStatesEnum.InitStore, _context, _context.GameManager.SyncGameManager.UserNow);
            _staleStateReporter = new PaymentsStaleStateReporter<FulfillmentStatesEnum>(
                _context,
                _fulfillmentStateMachine.CurrentStateId,
                new HashSet<FulfillmentStatesEnum> { FulfillmentStatesEnum.WaitPurchase },
                "FulfillmentFlow");
        }

        // PORTED_RVA: 0x5803e7c
        // PORTED_RVA: 0x5806754
        // PORTED_RVA: 0x580689c
        // PORTED_RVA: 0x5806970
        // PORTED_RVA: 0x5806a44
        // PORTED_RVA: 0x5806b18
        // PORTED_RVA: 0x5806bdc
        // PORTED_RVA: 0x5806cb0
        // PORTED_RVA: 0x5806d84
        // PORTED_RVA: 0x5806e48
        // PORTED_RVA: 0x5806f0c
        // PORTED_RVA: 0x5806fd0
        // PORTED_RVA: 0x5807094
        // PORTED_RVA: 0x5807168
        // PORTED_RVA: 0x580723c
        // PORTED_RVA: 0x5807308
        // PORTED_RVA: 0x58073f4
        // PORTED_RVA: 0x58074e0
        // PORTED_RVA: 0x58075cc
        // PORTED_RVA: 0x58076b8
        // PORTED_RVA: 0x58077a4
        // PORTED_RVA: 0x5807890
        // PORTED_RVA: 0x580797c
        // PORTED_RVA: 0x5807a68
        private StateMachine<FulfillmentStatesEnum, IContext> CreateStateMachine(IContext context)
        {
            var logger = new global::Framework.Legacy.Utility.Logger.Logger(new UnityLoggerContext(), "Payments", "FulfillmentFlow");
            StateMachine<FulfillmentStatesEnum, IContext> stateMachine = new StateMachine<FulfillmentStatesEnum, IContext>("FulfillmentFlow", logger);

            stateMachine.AddState(FulfillmentStatesEnum.InitStore)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_init_store", "", "", ""))
                .AddBehaviour(new InitStoreBehaviour())
                .AddCondition(FulfillmentStatesEnum.Connect, (state, ctx) => state.GetBehaviour<InitStoreBehaviour>().IsCompleted(ctx, ctx.Now));

            stateMachine.AddState(FulfillmentStatesEnum.Connect)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_connect", "", "", ""))
                .AddBehaviour(new ConnectStoreBehaviour())
                .AddCondition(FulfillmentStatesEnum.WaitForConnect, (state, ctx) => state.GetBehaviour<ConnectStoreBehaviour>().CompleteData == (true, FulfillmentStatesEnum.WaitForConnect))
                .AddCondition(FulfillmentStatesEnum.DefineCurrency, (state, ctx) => state.GetBehaviour<ConnectStoreBehaviour>().CompleteData == (true, FulfillmentStatesEnum.DefineCurrency))
                .AddCondition(FulfillmentStatesEnum.FetchProducts, (state, ctx) => state.GetBehaviour<ConnectStoreBehaviour>().CompleteData == (true, FulfillmentStatesEnum.FetchProducts));

            stateMachine.AddState(FulfillmentStatesEnum.WaitForConnect)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_wait_for_connect", "", "", ""))
                .AddBehaviour(new WaitForConnectStoreBehaviour(10f))
                .AddCondition(FulfillmentStatesEnum.Connect, (state, ctx) => state.GetBehaviour<WaitForConnectStoreBehaviour>().CompleteData.completed);

            stateMachine.AddState(FulfillmentStatesEnum.DefineCurrency)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_define_currency", "", "", ""))
                .AddBehaviour(new DefineCurrencyBehaviour(context))
                .AddCondition(FulfillmentStatesEnum.CreateRubStore, (state, ctx) => state.GetBehaviour<DefineCurrencyBehaviour>().CompleteData == (true, FulfillmentStatesEnum.CreateRubStore))
                .AddCondition(FulfillmentStatesEnum.FetchProducts, (state, ctx) => state.GetBehaviour<DefineCurrencyBehaviour>().CompleteData == (true, FulfillmentStatesEnum.FetchProducts));

            stateMachine.AddState(FulfillmentStatesEnum.FetchProducts)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_fetch_products", "", "", ""))
                .AddBehaviour(new FetchProductsBehaviour(context))
                .AddCondition(FulfillmentStatesEnum.FetchPurchase, (state, ctx) => state.GetBehaviour<FetchProductsBehaviour>().CompleteData.completed);

            stateMachine.AddState(FulfillmentStatesEnum.CreateRubStore)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_create_rub_store", "", "", ""))
                .AddBehaviour(new CreateRubStoreBehaviour())
                .AddCondition(FulfillmentStatesEnum.Connect, (state, ctx) => state.GetBehaviour<CreateRubStoreBehaviour>().CompleteData.completed);

            stateMachine.AddState(FulfillmentStatesEnum.FetchPurchase)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_fetch_purchase", "", "", ""))
                .AddBehaviour(new FetchPurchaseBehaviour())
                .AddCondition(FulfillmentStatesEnum.WaitPurchase, (state, ctx) => state.GetBehaviour<FetchPurchaseBehaviour>().CompleteData.completed);

            stateMachine.AddState(FulfillmentStatesEnum.WaitPurchase)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_wait_purchase", "", "", ""))
                .AddBehaviour(new WaitPurchaseBehaviour())
                .AddCondition(FulfillmentStatesEnum.VerifyPurchase, (state, ctx) => state.GetBehaviour<WaitPurchaseBehaviour>().CompleteData.completed);

            VerifyPurchaseBehaviour verifyPurchaseBehaviour = new VerifyPurchaseBehaviour(context);
            stateMachine.AddState(FulfillmentStatesEnum.VerifyPurchase)
                .AddBehaviour(verifyPurchaseBehaviour)
                .AddCondition(FulfillmentStatesEnum.WaitPurchase, (state, ctx) => state.GetBehaviour<VerifyPurchaseBehaviour>().CompleteData == (true, FulfillmentStatesEnum.WaitPurchase))
                .AddCondition(FulfillmentStatesEnum.UsePurchase, (state, ctx) => state.GetBehaviour<VerifyPurchaseBehaviour>().CompleteData == (true, FulfillmentStatesEnum.UsePurchase));

            stateMachine.AddState(FulfillmentStatesEnum.UsePurchase)
                .AddStartAction(() => _context.SendPurchaseFlowAnalytics("fulfillment_flow_use_purchase", verifyPurchaseBehaviour.LastVerifiedPurchase.productId, verifyPurchaseBehaviour.LastVerifiedPurchase.orderId, ""))
                .AddBehaviour(new UsePurchaseBehaviour(context))
                .AddCondition(FulfillmentStatesEnum.WaitPurchase, (state, ctx) => state.GetBehaviour<UsePurchaseBehaviour>().CompleteData.completed);

            return stateMachine;
        }

        // PORTED_RVA: 0x58059d4
        public void Purchase(string offerPaymentId, Action complete = null, Action<string> fail = null)
        {
            _purchaseClient.Purchase(offerPaymentId, complete, fail);
        }

        // PORTED_RVA: 0x57fda88
        public void RegisterOpsPurchase(OpsOrderScheme opsOrder)
        {
            _purchaseClient.RegisterOpsPurchase(opsOrder.ProductId, opsOrder.Receipt, opsOrder.Signature, opsOrder.TransactionId);
        }

        // PORTED_RVA: 0x58059ec
        public void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                return;
            }
            if (_context?.StoreSettings?.Id != PaymentsUtils.StoreGoogleV2)
            {
                return;
            }
            if (_context.Model.IsPaying)
            {
                return;
            }
            _fetchPurchasesOnResume = true;
        }

        // PORTED_RVA: 0x5805bc0
        private void FetchPurchasesOnResume()
        {
            if (!_fetchPurchasesOnResume)
            {
                return;
            }
            if (!_context.Model.IsInitialized || !_context.Model.IsConnected || _context.Model.IsPaying)
            {
                return;
            }
            if (_fulfillmentStateMachine.CurrentStateId != FulfillmentStatesEnum.WaitPurchase)
            {
                return;
            }
            _fetchPurchasesOnResume = false;
            _context.StoreSettings.StoreController.FetchPurchases();
        }

        // PORTED_RVA: 0x5805f40
        public void Update()
        {
            if (_context == null)
            {
                return;
            }
            try
            {
                _fulfillmentStateMachine.Update(_context, _context.GameManager.SyncGameManager.UserNow);
                _purchaseClient.Update();
                FetchPurchasesOnResume();
                _staleStateReporter.Update(_fulfillmentStateMachine.CurrentStateId, Time.deltaTime);
                _heartbeatTimer += Time.deltaTime;
                if (_heartbeatTimer >= 10f)
                {
                    _heartbeatTimer = 0f;
                    _context.Log(string.Format("supervisor tick: fulfillment={0}, purchase={1}, isPaying={2}, hasFlowData={3}", _fulfillmentStateMachine.CurrentStateId, _purchaseClient.CurrentStateId, _context.Model.IsPaying, _context.Model.GetPurchaseFlowData() != null));
                }
            }
            catch (Exception e)
            {
                _context.LogError(string.Format("PaymentsManagerSupervisor update loop exception: {0}", e));
                _context.Model.CrashlyticsLogError("PaymentsManagerSupervisor update loop exception", e.ToString());
            }
        }
    }
}
