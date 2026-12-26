// PORTED_CLASS: Assets.Core.Models.Actions.ReputationAdsActionDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class ReputationAdsActionDescription : AdsActionDescription
    {
        private readonly string _resourceId;
        private readonly double _amount;

        // PORTED_RVA: 0x5f69c44
        public ReputationAdsActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f69c4c
        // PORTED_RVA: 0x5f69d4c
        // PORTED_RVA: 0x5f6a28c
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            string modelId = arguments.GetString("reputation_model_id");
            ReputationActionLocalCommand command = new ReputationActionLocalCommand(entity, Id, modelId);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
