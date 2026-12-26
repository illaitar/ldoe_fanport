// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.WaitPurchaseBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class WaitPurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private readonly int _delayTicksMax = 10;
        private int _delayTicks;
        private int _ordersCount;

        // PORTED_RVA: 0x58259dc
        // PORTED_RVA: 0x58259e4
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; }

        // PORTED_RVA: 0x5826004
        public WaitPurchaseBehaviour()
        {
        }

        // PORTED_RVA: 0x58259ec
        public void Start(IContext context, INow now)
        {
            _ordersCount = 0;
        }

        // PORTED_RVA: 0x58259f4
        public void Update(IContext context, INow now)
        {
            int ordersCount = context.Model.OrdersToProcess.Pending.Count + context.Model.OrdersToProcess.Deferred.Count + context.Model.OrdersToProcess.Failed.Count;
            if (ordersCount == 0)
            {
                return;
            }
            if (ordersCount > 0 && _ordersCount != ordersCount)
            {
                context.Log(string.Format("update orders count, from: {0}, to: {1}, _delayTicks: {2}", _ordersCount, ordersCount, _delayTicks));
                _ordersCount = ordersCount;
                _delayTicks = _delayTicksMax;
                return;
            }
            if (_delayTicks > 0)
            {
                _delayTicks--;
                return;
            }
            context.Log("StartProcessingOrders");
            context.Model.StartProcessingOrders();
            CompleteData = (true, FulfillmentStatesEnum.VerifyPurchase);
        }

        // PORTED_RVA: 0x5825f74
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x5825f8c
        private void Reset()
        {
            _delayTicks = 0;
            _ordersCount = 0;
            CompleteData = (false, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x5825ff8
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
