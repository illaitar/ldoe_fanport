// PORTED_CLASS: Assets.Core.Models.Actions.AdsPlayerPerksActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class AdsPlayerPerksActionDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f66ff4
        public AdsPlayerPerksActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f66ff8
        // PORTED_RVA: 0x5f670e0
        // PORTED_RVA: 0x5f6755c
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            PerksActionRefreshLocalCommand command = new PerksActionRefreshLocalCommand(entity, Id);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
