// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.CheckBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using Utils;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class CheckBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<StatesEnum>
    {
        // PORTED_RVA: 0x580e6b8
        // PORTED_RVA: 0x580e6c0
        public (bool completed, StatesEnum nextStateId) CompleteData { get; private set; }

        // PORTED_RVA: 0x580f828
        public CheckBehaviour()
        {
        }

        // PORTED_RVA: 0x580e6c8
        public void Start(IContext context, INow now)
        {
            if (!context.Model.IsInitialized && !IsTestPayment())
            {
                context.LogError("Check rejected: store not initialized");
                context.Model.OnError("not_initialized", "not_initialized", "", false, true);
                CompleteData = (true, StatesEnum.Idle);
                return;
            }
            if (context.Model.IsPaying)
            {
                context.LogError("OnErrorAlreadyPaying");
                context.Model.OnError(context.ErrorAlreadyPaying, string.Empty, string.Empty, false, true);
                CompleteData = (true, StatesEnum.Idle);
                return;
            }
            if (HasUnconsumedOrder(context))
            {
                context.Log("Check rejected: unconsumed order exists");
                context.Model.OnError(context.ErrorAlreadyPaying, context.ErrorAlreadyPaying, string.Empty, true, true);
                CompleteData = (true, StatesEnum.Idle);
                return;
            }
            if (context.GameManager.IsAlphaVersion)
            {
                context.Log("Check rejected: alpha version");
                context.Model.OnError("error_alpha_version", "error_alpha_version", "", false, true);
                CompleteData = (true, StatesEnum.Idle);
                return;
            }
            context.Model.IsPaying = true;
            context.Log(string.Format("Check passed, isTestPayment: {0}", IsTestPayment()));
            CompleteData = (true, IsTestPayment() ? StatesEnum.TestPurchase : StatesEnum.Intent);
        }

        // PORTED_RVA: 0x580f218
        private bool HasUnconsumedOrder(IContext context)
        {
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            var unconsumed = context.Model.PurchasedProductsCollection.HasUnconsumedOrder(flowData.OfferPaymentDescription.StoreProduct);
            context.Log(string.Format("HasUnconsumedOrder {0}", unconsumed));
            return unconsumed.Item1;
        }

        // PORTED_RVA: 0x580f19c
        private bool IsTestPayment()
        {
            return Options.TestPayments || Options.IsSupportBuild;
        }

        // PORTED_RVA: 0x580f798
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x580f79c
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x580f7b4
        private void Reset()
        {
            CompleteData = (false, StatesEnum.Idle);
        }

        // PORTED_RVA: 0x580f81c
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
