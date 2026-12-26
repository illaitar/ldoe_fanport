// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CooldownResourceRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CooldownResourceRequirement : Requirement
    {
        private readonly string _resource;

        // PORTED_RVA: 0x475771c
        public CooldownResourceRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x47577d0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("resources")[_resource].GetAmount() < GameManager.Instance.TsNow.Now;
        }
    }
}
