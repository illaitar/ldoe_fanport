// PORTED_CLASS: Assets.Core.Models.Actions.SingleDailyRefreshByAdsDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class SingleDailyRefreshByAdsDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f6ab40
        public SingleDailyRefreshByAdsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f6ab48
        // PORTED_RVA: 0x5f6ac48
        // PORTED_RVA: 0x5f6b16c
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            long timerPeriod = arguments?.GetLong("timer_period") ?? 0L;
            SingleDailyRefreshLocalCommand command = new SingleDailyRefreshLocalCommand(entity, Id, timerPeriod);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
