// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ExperienceResourceLevelRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ExperienceResourceLevelRequirement : Requirement
    {
        // PORTED_RVA: 0x475e684
        public string Resource { get; }

        // PORTED_RVA: 0x475e68c
        public int Level { get; }

        // PORTED_RVA: 0x475e694
        public ExperienceResourceLevelRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Resource = descrNode.GetString("resource", "");
            Level = descrNode.GetInt("level", 0);
        }

        // PORTED_RVA: 0x475e778
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IExperienceResource resource = GetResource(entity);
            if (resource == null)
            {
                return false;
            }
            if (Level == 0)
            {
                if (resource is InfinityExperienceResource)
                {
                    return false;
                }
                return resource.CurrentLevelIndex >= resource.MaxLevelIndex;
            }
            return resource.CurrentLevelIndex >= Level;
        }

        // PORTED_RVA: 0x475e94c
        private IExperienceResource GetResource(IEntity entity)
        {
            if (!entity.Get<IResourceCollection>("resources").TryGetValue(Resource, out IResource resource))
            {
                return null;
            }
            return resource as IExperienceResource;
        }
    }
}
