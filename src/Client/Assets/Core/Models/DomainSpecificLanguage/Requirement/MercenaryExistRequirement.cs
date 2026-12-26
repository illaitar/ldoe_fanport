// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MercenaryExistRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MercenaryExistRequirement : Requirement
    {
        private readonly string _mercenaryId;

        // PORTED_RVA: 0x476a720
        public MercenaryExistRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _mercenaryId = descrNode.GetString("mercenary_id", "");
        }

        // PORTED_RVA: 0x476a7d0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !entity.Context.Player.NewMercenaries.GetMercenary(_mercenaryId).IsLeft;
        }
    }
}
