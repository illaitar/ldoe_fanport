// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EmptyGlobalMapActions
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EmptyGlobalMapActions : Requirement
    {
        // PORTED_RVA: 0x475a59c
        public EmptyGlobalMapActions(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475a604
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.GlobalMap.Actions.Count == 0;
        }
    }
}
