// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DeltaExperienceLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DeltaExperienceLevelAmount : Amount
    {
        private readonly string _experienceResource;
        private readonly int _levelsCount;

        // PORTED_RVA: 0x47ced88
        public DeltaExperienceLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _experienceResource = descrNode.GetString("experience_resource", string.Empty);
            _levelsCount = descrNode.GetInt("levels_count", 1);
        }

        // PORTED_RVA: 0x47cee4c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IExperienceResource resource = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_experienceResource);
            int currentLevelIndex = resource.CurrentLevelIndex;
            int target = resource.GetExperienceAmount(currentLevelIndex - 1 + _levelsCount);
            int current = currentLevelIndex < 1 ? 0 : resource.GetExperienceAmount(currentLevelIndex - 1);
            return target - current;
        }
    }
}
