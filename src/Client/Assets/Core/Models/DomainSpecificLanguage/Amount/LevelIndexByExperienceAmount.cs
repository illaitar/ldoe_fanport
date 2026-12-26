// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LevelIndexByExperienceAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LevelIndexByExperienceAmount : Amount
    {
        private readonly string _experienceResource;
        private readonly IAmount _experienceAmount;
        private readonly bool _useRequirement;

        // PORTED_RVA: 0x47d6750
        public LevelIndexByExperienceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _experienceResource = descrNode.GetString("experience_resource", string.Empty);
            _experienceAmount = BuildTyped<IAmount>(descrNode.GetNode("experience_amount"));
            _useRequirement = descrNode.GetBool("use_requirement", true);
        }

        // PORTED_RVA: 0x47d687c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResource(entity).GetLevelIndex(_experienceAmount.Generate(entity, arguments), _useRequirement);
        }

        // PORTED_RVA: 0x47d69dc
        public IExperienceResource GetResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_experienceResource);
        }
    }
}
