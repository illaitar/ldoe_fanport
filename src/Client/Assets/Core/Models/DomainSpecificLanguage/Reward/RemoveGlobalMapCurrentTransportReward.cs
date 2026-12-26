// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveGlobalMapCurrentTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveGlobalMapCurrentTransportReward : Reward
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x47139a4
        public RemoveGlobalMapCurrentTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", "motorcycle");
        }

        // PORTED_RVA: 0x4713a30
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = entity.Get<TransportModels>("transport").Get<TransportModel>(_transportId);
            transport.Resources.Get<IResource>("motorcycle_ride").SetAmount(0.0);
            entity.Context.Player.Transport.ClearCurrent();
            return new EmptyRewardResult(Type);
        }
    }
}
