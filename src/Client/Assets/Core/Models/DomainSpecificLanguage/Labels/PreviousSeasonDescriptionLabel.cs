// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.PreviousSeasonDescriptionLabel
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class PreviousSeasonDescriptionLabel : ILabel
    {
        private readonly ILabel _fallbackSeasonId;

        // PORTED_RVA: 0x4671544
        public PreviousSeasonDescriptionLabel(IDictionary<string, object> descrNode)
        {
            _fallbackSeasonId = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("fallback_season_id", "empty"));
        }

        // PORTED_RVA: 0x46716a4
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return BattlePassHelper.SeasonsTimeline.GetPreviousSeasonDescription(entity.Context.Player).NullIfEmpty()
                ?? _fallbackSeasonId.GetLabel(entity.Context.Player, entity.Context.Arguments);
        }
    }
}
