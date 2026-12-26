// PORTED_CLASS: Assets.Core.Models.Actions.InsuranceReviveActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class InsuranceReviveActionDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f68d3c
        public InsuranceReviveActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f68d40
        // PORTED_RVA: 0x5f68e40
        // PORTED_RVA: 0x5f69418
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            string locationId = arguments != null && arguments.ContainsKey("location") && arguments.GetEntity("location") is LocationModel locationModel
                ? locationModel.Id
                : string.Empty;
            InsuranceReviveActionLocalCommand command = new InsuranceReviveActionLocalCommand(entity, Id, locationId);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
