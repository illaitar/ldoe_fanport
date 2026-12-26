// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LiveOpsEventResourceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LiveOpsEvent;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LiveOpsEventResourceAmount : Amount
    {
        public string Model
        {
            // PORTED_RVA: 0x47d731c
            get;
        }

        public string Resource
        {
            // PORTED_RVA: 0x47d7324
            get;
        }

        // PORTED_RVA: 0x47d732c
        public LiveOpsEventResourceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
            Resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47d73fc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.EventModelStorage.GetModel<LiveOpsEventModel>(Model).Resources[Resource].GetAmount();
        }
    }
}
