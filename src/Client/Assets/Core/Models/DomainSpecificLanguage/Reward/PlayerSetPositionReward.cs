// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerSetPositionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerSetPositionReward : Reward
    {
        private readonly IPointOfInterest _point;

        // PORTED_RVA: 0x470afa8
        public PlayerSetPositionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }

        // PORTED_RVA: 0x470b040
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            LocationModel location = (LocationModel)arguments.GetObject("location");
            Vector3 position = _point.Generate(player, location, player.Character);
            player.Character.SetPosition(position, true, true, true);
            return new EmptyRewardResult(Type);
        }
    }
}
