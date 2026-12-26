// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ZombieExplorationContractMaxAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ZombieExplorationContractMaxAmount : Amount
    {
        // PORTED_RVA: 0x47ecc4c
        public ZombieExplorationContractMaxAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ecc54
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            foreach (ZombieExplorationContractModel contract in entity.Context.Player.ZombieExplorationContracts.ActiveContracts)
            {
                if (contract.Completed)
                {
                    return entity.Context.References.ZombieExplorationContractsView[contract.Description.Id].AmountMax;
                }
            }
            return 0.0;
        }
    }
}
