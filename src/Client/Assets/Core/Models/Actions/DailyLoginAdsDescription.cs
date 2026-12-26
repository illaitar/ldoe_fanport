// PORTED_CLASS: Assets.Core.Models.Actions.DailyLoginAdsDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class DailyLoginAdsDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f68358
        public DailyLoginAdsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f6835c
        // PORTED_RVA: 0x5f68510
        // PORTED_RVA: 0x5f68a50
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            DailyLoginModel dailyLogin = entity.Context.Player.DailyLogin;
            DailyLoginAdsLocalCommand command = new DailyLoginAdsLocalCommand(entity, Id, dailyLogin.GetCurrentIntervalNumber(), dailyLogin.CurrentPeriodEndTs);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }

        // PORTED_RVA: 0x5f68444
        protected override void OnAfterPay(IEntity entity, IArguments arguments, ILocalCommand command)
        {
            base.OnAfterPay(entity, arguments, command);
            entity.Context.Player.DailyLogin.UpdateAdsTs();
        }
    }
}
