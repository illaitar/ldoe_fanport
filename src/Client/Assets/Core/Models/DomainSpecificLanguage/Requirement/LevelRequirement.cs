// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LevelRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LevelRequirement : Requirement
    {
        private readonly int _level;
        private readonly string _resource;

        // PORTED_RVA: 0x476856c
        public int Level => _level;

        // PORTED_RVA: 0x4768258
        public LevelRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _level = descrNode.GetInt("level", 0);
            _resource = descrNode.GetString("resource", "experience");
        }

        // PORTED_RVA: 0x4768574
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetExperienceResource(entity).CurrentLevelIndex + 1 >= _level;
        }

        // PORTED_RVA: 0x47683fc
        public IExperienceResource GetExperienceResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_resource);
        }
    }
}
