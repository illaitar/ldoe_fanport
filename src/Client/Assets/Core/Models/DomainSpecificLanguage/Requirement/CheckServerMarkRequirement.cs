// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CheckServerMarkRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CheckServerMarkRequirement : Requirement
    {
        private readonly string _mark;

        // PORTED_RVA: 0x47560fc
        public CheckServerMarkRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _mark = descrNode.GetString("mark", "");
        }

        // PORTED_RVA: 0x47561b0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.SyncModels.UserEntities.UserEntity.Marks.HasMark(_mark);
        }
    }
}
