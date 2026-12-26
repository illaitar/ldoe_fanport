// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExperienceResourceLevelAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ExperienceResourceLevelAmount : Amount
    {
        private readonly string _resource;

        public string Resource
        {
            // PORTED_RVA: 0x47d0aac
            get => _resource;
        }

        // PORTED_RVA: 0x47d0ab4
        public ExperienceResourceLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47d0b40
        public IExperienceResource GetResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_resource);
        }

        // PORTED_RVA: 0x47d0cb0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResource(entity, arguments).CurrentLevelIndex;
        }
    }
}
