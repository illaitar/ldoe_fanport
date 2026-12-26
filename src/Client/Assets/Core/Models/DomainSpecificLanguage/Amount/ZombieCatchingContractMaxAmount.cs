// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ZombieCatchingContractMaxAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.ZombieContracts.ZombieCatchingContracts;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ZombieCatchingContractMaxAmount : Amount
    {
        // PORTED_RVA: 0x47ec99c
        public ZombieCatchingContractMaxAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ec9a4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            foreach (ZombieCatchingContractModel contract in entity.Context.Player.ZombieCatchingContracts.ActiveContracts)
            {
                if (contract.Completed)
                {
                    return entity.Context.References.ZombieCatchingContractsView[contract.Description.Id].AmountMax;
                }
            }
            return 0.0;
        }
    }
}
