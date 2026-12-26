// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TransactionRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class TransactionRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransactionRequirement>
    {
        private readonly global::Assets.Core.Models.Transactions _transactions;

        // PORTED_RVA: 0x47c52d0
        public TransactionRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransactionRequirement requirement)
            : base(entity, requirement)
        {
            _transactions = entity.Context.TransactionManager.Transactions;
        }

        // PORTED_RVA: 0x47c53c0
        protected override void OnAttach()
        {
            _transactions.UsedTransaction.OnChange += OnUsedTransactionChanged;
        }

        // PORTED_RVA: 0x47c549c
        private void OnUsedTransactionChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c54e4
        protected override void OnDetach()
        {
            _transactions.UsedTransaction.OnChange -= OnUsedTransactionChanged;
        }
    }
}
