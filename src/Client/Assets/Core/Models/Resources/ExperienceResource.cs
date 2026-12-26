// PORTED_CLASS: Assets.Core.Models.Resources.ExperienceResource
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;

namespace Assets.Core.Models.Resources
{
    public class ExperienceResource : ExperienceResourceBase<ExperienceResourceDescription>
    {
        // PORTED_RVA: 0x5c13f8c
        public ExperienceResource(string id, ExperienceResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
        }
    }
}
