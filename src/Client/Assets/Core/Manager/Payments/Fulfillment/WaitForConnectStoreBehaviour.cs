// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.WaitForConnectStoreBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class WaitForConnectStoreBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private readonly float _delayInSeconds;
        private float _timer;

        // PORTED_RVA: 0x5825734
        // PORTED_RVA: 0x582573c
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.Connect);

        // PORTED_RVA: 0x5825744
        public WaitForConnectStoreBehaviour(float delayInSeconds)
        {
            _delayInSeconds = delayInSeconds;
        }

        // PORTED_RVA: 0x58257c0
        public void Start(IContext context, INow now)
        {
            context.Log(string.Format("WaitForConnectStore: store not connected, retry connect in {0}s", _delayInSeconds));
            _timer = 0f;
        }

        // PORTED_RVA: 0x58258c0
        public void Update(IContext context, INow now)
        {
            if (_timer <= _delayInSeconds)
            {
                _timer += Time.deltaTime;
            }
            else
            {
                CompleteData = (true, FulfillmentStatesEnum.Connect);
            }
        }

        // PORTED_RVA: 0x5825950
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x5825968
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.Connect);
        }

        // PORTED_RVA: 0x58259d0
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
