// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExperienceResourceRecountedLevelAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ExperienceResourceRecountedLevelAmount : Amount
    {
        private readonly string _resource;
        private double _prevExperienceAmount = -1.0;
        private int _prevRecountedIndex;

        // PORTED_RVA: 0x47d0d6c
        public ExperienceResourceRecountedLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47d0e08
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResourceRecountedLevelIndex(GetResource(entity, arguments));
        }

        // PORTED_RVA: 0x47d0e2c
        public IExperienceResource GetResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_resource);
        }

        // PORTED_RVA: 0x47d0f9c
        public int GetResourceRecountedLevelIndex(IExperienceResource resource)
        {
            double experienceAmount = resource.ExperienceAmount;
            if (Math.Abs(_prevExperienceAmount - experienceAmount) > 0.001)
            {
                _prevExperienceAmount = experienceAmount;
                _prevRecountedIndex = resource.RecountedLevelIndex;
            }
            return _prevRecountedIndex;
        }
    }
}
