// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.FetchPurchaseBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class FetchPurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        // PORTED_RVA: 0x581e218
        // PORTED_RVA: 0x581e220
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.WaitPurchase);

        // PORTED_RVA: 0x581e5cc
        public FetchPurchaseBehaviour()
        {
        }

        // PORTED_RVA: 0x581e228
        public void Start(IContext context, INow now)
        {
            context.Log("FetchPurchase: model attached, requesting unconsumed purchases");
            context.Model.SetIsInitialized(true, true);
            context.Model.Attach();
            context.StoreSettings.StoreController.FetchPurchases();
            CompleteData = (true, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x581e53c
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x581e540
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x581e558
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x581e5c0
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
