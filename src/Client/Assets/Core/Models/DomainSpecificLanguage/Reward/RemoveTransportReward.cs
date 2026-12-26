// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveTransportReward : Reward
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x4714d10
        public RemoveTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", "");
        }

        // PORTED_RVA: 0x4714d9c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IndexedTransportModels transports = entity.Context.Location.LocationTransports;
            foreach (TransportModel transport in transports)
            {
                if (transport.Id == _transportId)
                {
                    transports.RemoveItem(transports.GetIndex(transport));
                    break;
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
