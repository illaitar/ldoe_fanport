// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DeltaAmountExperienceLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DeltaAmountExperienceLevelAmount : Amount
    {
        private readonly string _experienceResource;
        private readonly IAmount _levelsCountAmount;

        // PORTED_RVA: 0x47ce884
        public DeltaAmountExperienceLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _experienceResource = descrNode.GetString("experience_resource", string.Empty);
            _levelsCountAmount = BuildTyped<IAmount>(descrNode.GetValue("levels_count_amount", (object)1));
        }

        // PORTED_RVA: 0x47cea0c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IExperienceResource resource = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_experienceResource);
            int currentLevelIndex = resource.CurrentLevelIndex;
            int levelsCount = (int)_levelsCountAmount.Generate(entity, arguments);
            int target = resource.GetExperienceAmount(currentLevelIndex - 1 + levelsCount);
            int current = currentLevelIndex < 1 ? 0 : resource.GetExperienceAmount(currentLevelIndex - 1);
            return target - current;
        }
    }
}
