// PORTED_CLASS: Assets.Core.Models.Actions.AdsActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class AdsActionDescription : ActionDescription
    {
        // PORTED_RVA: 0x5f66914
        public AdsActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f66980
        // PORTED_RVA: 0x5f66b20
        // PORTED_RVA: 0x5f66f9c
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            ActionLocalCommand command = new ActionLocalCommand(entity, Id);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }

        // PORTED_RVA: 0x5f66a68
        protected override void OnAfterPay(IEntity entity, IArguments arguments, ILocalCommand command)
        {
            entity.Context.LocalCommandController.Cancel(command);
        }
    }
}
