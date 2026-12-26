// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetCurrentRidePlayerTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetCurrentRidePlayerTransportReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _currentTransport;

        // PORTED_RVA: 0x4723798
        public SetCurrentRidePlayerTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _currentTransport = descrNode.GetString("current_transport", string.Empty);
        }

        // PORTED_RVA: 0x4723828
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (TransportModel transportModel in entity.Context.Player.Transport.GetAllTransport())
            {
                if (transportModel.Resources.TryGetValue("motorcycle_ride", out IResource resource))
                {
                    resource.SetAmount(transportModel.Id == _currentTransport ? 1.0 : 0.0);
                }
            }

            return EmptyRewardResult.Instance;
        }
    }
}
