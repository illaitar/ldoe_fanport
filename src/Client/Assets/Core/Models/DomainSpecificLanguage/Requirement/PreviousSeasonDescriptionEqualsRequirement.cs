// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PreviousSeasonDescriptionEqualsRequirement
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PreviousSeasonDescriptionEqualsRequirement : Requirement
    {
        private readonly ILabel _id;

        // PORTED_RVA: 0x4772548
        public PreviousSeasonDescriptionEqualsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = BuildDescription<ILabel>(descrNode.GetValue("id", ""));
        }

        // PORTED_RVA: 0x47726cc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return BattlePassHelper.SeasonsTimeline.GetPreviousSeasonDescription(entity.Context.Player) == _id.GetLabel(entity, arguments);
        }
    }
}
