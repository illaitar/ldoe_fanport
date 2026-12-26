// PORTED_CLASS: Assets.Core.Models.Actions.BattlePassAdsActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class BattlePassAdsActionDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f675b4
        public BattlePassAdsActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f675b8
        // PORTED_RVA: 0x5f676b8
        // PORTED_RVA: 0x5f67c78
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            long seasonEndTs = arguments.GetLong("season_end_ts");
            long experienceAmount = arguments.GetLong("experience_amount");
            BattlePassAdsLocalCommand command = new BattlePassAdsLocalCommand(entity, Id, seasonEndTs, experienceAmount);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
