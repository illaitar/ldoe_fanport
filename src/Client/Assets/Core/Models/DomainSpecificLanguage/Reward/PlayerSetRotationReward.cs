// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerSetRotationReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerSetRotationReward : Reward
    {
        private readonly Vector3 _rotation;

        // PORTED_RVA: 0x470b27c
        public PlayerSetRotationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _rotation = descrNode.GetVector3("rotation");
        }

        // PORTED_RVA: 0x470b2f8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((Player)entity).Character.SetRotation(_rotation);
            return new EmptyRewardResult(Type);
        }
    }
}
