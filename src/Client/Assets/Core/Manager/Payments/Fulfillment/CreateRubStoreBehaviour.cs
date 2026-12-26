// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.CreateRubStoreBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class CreateRubStoreBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        // PORTED_RVA: 0x581a324
        // PORTED_RVA: 0x581a32c
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.Connect);

        // PORTED_RVA: 0x581a618
        public CreateRubStoreBehaviour()
        {
        }

        // PORTED_RVA: 0x581a334
        public void Start(IContext context, INow now)
        {
            StoreSettings settings = context.SelectRubStoreSettings();
            context.Log("CreateRubStore: selected settings " + settings.GetType().Name);
            context.SetStore(settings);
            context.CallStoreChanged();
            CompleteData = (true, FulfillmentStatesEnum.Connect);
        }

        // PORTED_RVA: 0x581a588
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x581a58c
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x581a5a4
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.Connect);
        }

        // PORTED_RVA: 0x581a60c
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
