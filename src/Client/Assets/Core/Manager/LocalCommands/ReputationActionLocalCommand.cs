// PORTED_CLASS: Assets.Core.Manager.LocalCommands.ReputationActionLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class ReputationActionLocalCommand : ActionLocalCommand
    {
        private readonly string _modelId;

        // PORTED_RVA: 0x585e030
        public override string Type => "reputation_ads_local_command";

        // PORTED_RVA: 0x585e070
        public ReputationActionLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _modelId = initNode.GetString("reputation_model_id", "");
        }

        // PORTED_RVA: 0x585e10c
        public ReputationActionLocalCommand(IEntity entity, string actionDescriptionId, string modelId) : base(entity, actionDescriptionId)
        {
            _modelId = modelId;
        }

        // PORTED_RVA: 0x585e14c
        protected override void OnExecute()
        {
            Entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(_modelId)?.IncrementAdsWatchedCount();
        }

        // PORTED_RVA: 0x585e23c
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("reputation_model_id", _modelId);
        }
    }
}
