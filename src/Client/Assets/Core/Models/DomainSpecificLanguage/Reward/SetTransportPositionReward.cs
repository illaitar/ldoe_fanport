// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetTransportPositionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetTransportPositionReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly Vector3 _position;
        private readonly float _rotation;

        // PORTED_RVA: 0x4727db8
        public SetTransportPositionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _position = descrNode.GetVector3("position", default);
            _rotation = descrNode.GetFloat("rotation", 0f);
        }

        // PORTED_RVA: 0x4727e64
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity is TransportModel transportModel)
            {
                transportModel.ResetPosition(_position, _rotation);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
