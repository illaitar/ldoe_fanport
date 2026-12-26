// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransactionRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransactionRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _transaction;
        private readonly long _startTransactionTs;
        private readonly long _endTransactionTs;

        // PORTED_RVA: 0x477ce54
        public TransactionRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transaction = global::Extensions.RawNodeExtension.GetString(descrNode, "transaction", string.Empty);
            _startTransactionTs = global::Extensions.RawNodeExtension.GetLong(descrNode, "start_transaction_ts");
            _endTransactionTs = global::Extensions.RawNodeExtension.GetLong(descrNode, "end_transaction_ts");
        }

        // PORTED_RVA: 0x477cf68
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Context.TransactionManager.Transactions.AnyUsedTransaction(_transaction, _startTransactionTs, _endTransactionTs);
        }
    }
}
