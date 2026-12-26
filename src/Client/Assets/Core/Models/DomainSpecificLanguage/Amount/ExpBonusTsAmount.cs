// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExpBonusTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ExpBonusTsAmount : Amount
    {
        // PORTED_RVA: 0x47d0924
        public ExpBonusTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d0928
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Context.SyncModels.UserModel.ExpBonus * 0.001;
        }
    }
}
