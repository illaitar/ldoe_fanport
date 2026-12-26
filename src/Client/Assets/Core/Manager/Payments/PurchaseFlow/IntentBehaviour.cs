// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.IntentBehaviour
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Manager.Requests;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class IntentBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<StatesEnum>
    {
        // PORTED_RVA: 0x580fb3c
        // PORTED_RVA: 0x580fb44
        public (bool completed, StatesEnum nextStateId) CompleteData { get; private set; } = (false, StatesEnum.Idle);

        // PORTED_RVA: 0x580fd9c
        public IntentBehaviour()
        {
        }

        // PORTED_RVA: 0x580fb4c
        // PORTED_RVA: 0x5810984
        // PORTED_RVA: 0x5811480
        public async void Start(IContext context, INow now)
        {
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            IDictionary<string, string> payload = context.GetPaymentSessionModel().Data.Payload;
            context.Log("Intent: requesting purchase intent for offer '" + flowData.OfferPaymentId + "'");
            IEither<string, string> result = await SendAddPurchaseIntentRequest(flowData.OfferPaymentId, payload, context).ContinueInMainThread();
            if (result.IsRight)
            {
                context.Log("Intent: purchase intent created");
                CompleteData = (true, StatesEnum.RealPurchase);
            }
            else
            {
                string error = result.AsLeft;
                context.LogError("Intent: add_purchase_intent failed: '" + error + "'");
                context.Model.AnalyticsLogError("intent_failed", flowData.OfferPaymentDescription.StoreProduct);
                context.Model.OnError(error, error, string.Empty, true, false);
                CompleteData = (true, StatesEnum.Idle);
            }
        }

        // PORTED_RVA: 0x580fc10
        // PORTED_RVA: 0x580fe10
        // PORTED_RVA: 0x580fe78
        // PORTED_RVA: 0x580fe80
        // PORTED_RVA: 0x580fec0
        // PORTED_RVA: 0x580fefc
        // PORTED_RVA: 0x580ff38
        // PORTED_RVA: 0x581092c
        private async IAwaiter<IEither<string, string>> SendAddPurchaseIntentRequest(string offerPaymentId, IDictionary<string, string> payload, IContext context)
        {
            if (context.CheatConditionsProvider.ShouldFailAtAddPurchaseIntent)
            {
                return new Left<string, string>(string.Format("Refusing to send purchase intent because failure provider option was {0}", true));
            }
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams["offer_id"] = offerPaymentId;
            requestParams["store_provider_id"] = context.StoreSettings.Id;
            if (payload != null)
            {
                requestParams.Merge(payload);
            }
            Dictionary<string, string> filtered = requestParams
                .Where(pair => pair.Value != null)
                .ToDictionary(pair => pair.Key, pair => pair.Value);
            Request request = await context.GameManager.RequestManager.SendSocketRequest("add_purchase_intent", filtered, null, null).ContinueInMainThread();
            string error = request.GetError();
            if (!string.IsNullOrEmpty(error))
            {
                return new Left<string, string>(error);
            }
            return new Right<string, string>("Response: " + request.GetResponse() + ". Error response: " + error);
        }

        // PORTED_RVA: 0x580fd0c
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x580fd10
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x580fd28
        private void Reset()
        {
            CompleteData = (false, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x580fd90
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
