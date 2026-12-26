// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CodeLocationRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CodeLocationRequirement : Requirement
    {
        private readonly string _code;

        // PORTED_RVA: 0x47567bc
        public string Code => _code;

        // PORTED_RVA: 0x47567c4
        public CodeLocationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _code = descrNode.GetString("code", "");
        }

        // PORTED_RVA: 0x4756878
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary[_code].CheckUnlocked();
        }
    }
}
