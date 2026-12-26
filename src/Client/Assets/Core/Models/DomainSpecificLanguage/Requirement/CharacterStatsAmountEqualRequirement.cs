// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterStatsAmountEqualRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterStatsAmountEqualRequirement : Requirement
    {
        private const double Tolerance = 1E-05d;

        private readonly string _stat;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4754ed4
        public string Stat => _stat;

        // PORTED_RVA: 0x4754edc
        public CharacterStatsAmountEqualRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _stat = descrNode.GetString("stat", "");
            _amount = BuildDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4755080
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IResource stat = entity.Get<IResourceCollection>("stats")[_stat];
            double targetAmount = _amount.Generate(entity, arguments);
            return Math.Abs(stat.GetAmount() - targetAmount) < Tolerance;
        }
    }
}
