// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ProbabilityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ProbabilityRequirement : Requirement
    {
        private readonly string _random;

        // PORTED_RVA: 0x4772814
        public IAmount Probability { get; }

        // PORTED_RVA: 0x477281c
        public ProbabilityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Probability = BuildDescription<IAmount>(descrNode.GetValue<object>("probability"));
            _random = descrNode.GetString("random", "");
        }

        // PORTED_RVA: 0x47729b0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetRange(entity, 0f, 1f) < Probability.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x4772a98
        private float GetRange(IEntity entity, float min, float max)
        {
            if (string.IsNullOrEmpty(_random))
            {
                return Random.Range(min, max);
            }
            return entity.Context.Player.RandomModels[_random].FromRange(min, max);
        }
    }
}
