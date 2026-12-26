// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ExperienceMaxRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ExperienceMaxRequirement : Requirement
    {
        private readonly string _experienceResource;

        // PORTED_RVA: 0x475dea4
        public string ExperienceResource => _experienceResource;

        // PORTED_RVA: 0x475deac
        public ExperienceMaxRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _experienceResource = descrNode.GetString("experience_resource", "");
        }

        // PORTED_RVA: 0x475df60
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IExperienceResource resource = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_experienceResource);
            return resource.GetAmount() >= resource.Levels[resource.MaxLevelIndex].ExperienceAmount;
        }
    }
}
