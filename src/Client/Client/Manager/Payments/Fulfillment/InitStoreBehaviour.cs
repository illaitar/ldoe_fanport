// PORTED_CLASS: Client.Manager.Payments.Fulfillment.InitStoreBehaviour
using Assets.Core.Manager.Payments;
using Assets.Core.Manager.Payments.Fulfillment;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Payments.Fulfillment
{
    public class InitStoreBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        // PORTED_RVA: 0x4d906b8
        // PORTED_RVA: 0x4d906c0
        public (bool, FulfillmentStatesEnum) CompleteData { get; private set; }

        // PORTED_RVA: 0x4d906c8
        public void Start(IContext context, INow now)
        {
            var settings = context.SelectStoreSettings();
            context.Log("InitStore: selected settings " + settings.GetType().Name);
            context.SetStore(settings);
            context.CallStoreChanged();
            CompleteData = (true, FulfillmentStatesEnum.Connect);
        }

        // PORTED_RVA: 0x4d9091c
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x4d90920
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x4d90938
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.InitStore);
        }

        // PORTED_RVA: 0x4d909a0
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.Item1;
        }

        // PORTED_RVA: 0x4d909ac
        public InitStoreBehaviour()
        {
        }
    }
}
