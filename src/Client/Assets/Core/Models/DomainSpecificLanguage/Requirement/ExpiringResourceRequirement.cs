// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ExpiringResourceRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ExpiringResourceRequirement : Requirement
    {
        private readonly string _resource;
        private readonly int _amount;
        private readonly int _maxAmount;

        // PORTED_RVA: 0x475eae0
        public string Resource => _resource;

        // PORTED_RVA: 0x475eae8
        public ExpiringResourceRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
            _amount = descrNode.GetInt("amount", 0);
            _maxAmount = descrNode.GetInt("max_amount", 0);
        }

        // PORTED_RVA: 0x475ec00
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _maxAmount - (int)GetExpiringResource(entity, arguments).GetAmount() >= _amount;
        }

        // PORTED_RVA: 0x475ec60
        protected ExpiringResource GetExpiringResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("resources").Get<ExpiringResource>(_resource);
        }
    }
}
