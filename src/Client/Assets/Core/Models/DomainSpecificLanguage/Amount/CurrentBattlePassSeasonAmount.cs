// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CurrentBattlePassSeasonAmount
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CurrentBattlePassSeasonAmount : Amount
    {
        // PORTED_RVA: 0x47cdc94
        public CurrentBattlePassSeasonAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47cdc98
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return BattlePassHelper.GetCurrentSeasonNumber(entity.Context.Player);
        }
    }
}
