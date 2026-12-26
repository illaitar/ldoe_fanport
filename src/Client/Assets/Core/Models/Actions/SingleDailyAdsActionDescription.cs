// PORTED_CLASS: Assets.Core.Models.Actions.SingleDailyAdsActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class SingleDailyAdsActionDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f6a3f4
        public SingleDailyAdsActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f6a3fc
        // PORTED_RVA: 0x5f6a4fc
        // PORTED_RVA: 0x5f6aae8
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            string slotId = arguments?.GetString("slot_id") ?? string.Empty;
            long timerPeriod = arguments?.GetLong("timer_period") ?? 0L;
            SingleDailyLocalCommand command = new SingleDailyLocalCommand(entity, Id, slotId, timerPeriod);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
