// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RFMFrequencyAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transaction;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RFMFrequencyAmount : Amount
    {
        private readonly HashSet<string> _userTransactions;

        // PORTED_RVA: 0x47e2acc
        public RFMFrequencyAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _userTransactions = descrNode.GetHashSetString("user_transactions");
        }

        // PORTED_RVA: 0x47e2b44
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            long count = 0;
            foreach (List<TransactionModel> list in entity.Context.TransactionManager.Transactions.UsedTransaction.Values)
            {
                if (list.Count > 0 && !_userTransactions.Contains(list[0].Description.Id))
                {
                    count += list.Count;
                }
            }
            return count;
        }
    }
}
