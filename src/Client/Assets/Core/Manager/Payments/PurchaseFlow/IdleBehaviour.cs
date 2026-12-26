// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlow.IdleBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.PurchaseFlow
{
    public class IdleBehaviour : IStateBehaviour<IContext>
    {
        // PORTED_RVA: 0x580fb34
        public IdleBehaviour()
        {
        }

        // PORTED_RVA: 0x580f830
        public void Start(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x580f834
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x580f838
        public IContext Complete(IContext context, INow now)
        {
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            context.Log("Idle complete: starting payment session for offer '" + flowData.OfferPaymentId + "'");
            flowData.Start();
            return context;
        }

        // PORTED_RVA: 0x580fa08
        public bool IsCompleted(IContext context, INow now)
        {
            PurchaseFlowData flowData = context.Model.GetPurchaseFlowData();
            return flowData != null && flowData.IsReadyToStart();
        }
    }
}
