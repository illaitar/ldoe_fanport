// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.UsePurchaseBehaviour
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class UsePurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x581f160
        // PORTED_RVA: 0x581f168
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.WaitPurchase);

        // PORTED_RVA: 0x581f0d8
        public UsePurchaseBehaviour(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x581f170
        public void Start(IContext context, INow now)
        {
            if (context.CheatConditionsProvider.ShouldFailAtUseAll)
            {
                string error = string.Format("Refusing to use transactions because failure provider option was {0}", context.CheatConditionsProvider.ShouldFailAtUseAll);
                context.Log("[CHEATS] ShouldFailAtUseAll: " + error);
                bool onlyRewards = context.GameManager.TransactionManager.SendUnusedRewardErrors(error);
                OnFailUseAll(error, onlyRewards);
                return;
            }
            context.Log("UsePurchase: BulkUseAllTransactions start");
            context.GameManager.TransactionManager.BulkUseAllTransactions(OnSuccessUseAll, OnFailUseAll);
        }

        // PORTED_RVA: 0x581f908
        private void OnSuccessUseAll()
        {
            _context.Log("OnSuccessUseAll");
            _context.Model.OnPurchaseSuccessFinish();
            CompleteData = (true, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x581f574
        private void OnFailUseAll(string response, bool onlyRewards)
        {
            _context.Log("OnFailUseAll, response: " + response);
            if (string.IsNullOrEmpty(response))
            {
                _context.LogError("UsePurchase: OnFailUseAll with empty response (means ack)");
                return;
            }
            _context.Model.OnError(response, response, string.Empty, true, false);
            if (!onlyRewards)
            {
                _context.Model.AnalyticsLogError("use_all_server_failed", string.Empty);
            }
            Finish();
        }

        // PORTED_RVA: 0x581fab4
        private void Finish()
        {
            CompleteData = (true, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x581fb1c
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x581fb20
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x581fb38
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x581fba0
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
