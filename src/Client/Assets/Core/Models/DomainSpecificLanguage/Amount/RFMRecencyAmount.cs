// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RFMRecencyAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transaction;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RFMRecencyAmount : Amount
    {
        private readonly HashSet<string> _userTransactions;

        // PORTED_RVA: 0x47e3264
        public RFMRecencyAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _userTransactions = descrNode.GetHashSetString("user_transactions");
        }

        // PORTED_RVA: 0x47e32dc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            long maxTs = 0;
            foreach (List<TransactionModel> list in entity.Context.TransactionManager.Transactions.UsedTransaction.Values)
            {
                if (list.Count > 0 && !_userTransactions.Contains(list[0].Description.Id))
                {
                    foreach (TransactionModel transaction in list)
                    {
                        if (maxTs <= transaction.Ts)
                        {
                            maxTs = transaction.Ts;
                        }
                    }
                }
            }

            if (maxTs == 0)
            {
                return int.MaxValue;
            }

            return Math.Max(0, (int)((entity.Context.TsNow.Now - maxTs) / 86400.0));
        }
    }
}
