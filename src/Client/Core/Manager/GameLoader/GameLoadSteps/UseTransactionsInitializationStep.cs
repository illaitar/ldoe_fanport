namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class UseTransactionsInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "use_transaction";
        public override string StepDescription => "Инициализируем менеджер завершенных транзакций";

        public UseTransactionsInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Manager.TransactionManager transactionManager = _manager.TransactionManager;
            if (transactionManager.Transactions.UnusedTransaction.Count > 0)
            {
                global::Assets.Core.Manager.Requests.Socket.SocketRequest.Unfreeze();
            }

            transactionManager.OnInitComplete += OnTransactionManagerInitComplete;
            transactionManager.FirstApplyTransactions();
            CallCompleted();
        }

        private void OnTransactionManagerInitComplete()
        {
            _manager.TransactionManager.OnInitComplete -= OnTransactionManagerInitComplete;
            CallCompleted();
        }
    }
}
