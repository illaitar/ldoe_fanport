// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterStatsAmountRequirement
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterStatsAmountRequirement : Requirement
    {
        private readonly string _stat;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x475531c
        public string Stat => _stat;

        // PORTED_RVA: 0x4755324
        public CharacterStatsAmountRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _stat = descrNode.GetString("stat", "");
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4755500
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IResource stat = entity.Get<IResourceCollection>("stats")[_stat];
            double targetAmount = _amount.Generate(entity, arguments);
            return stat.GetAmount() >= targetAmount;
        }
    }
}
