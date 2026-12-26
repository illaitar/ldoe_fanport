// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TeleportPlayerTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TeleportPlayerTransportReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _transportId;
        private readonly IPointOfInterest _point;
        private readonly float _rotation;
        private readonly bool _hasRotation;

        // PORTED_RVA: 0x4732e04
        public TeleportPlayerTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", string.Empty);
            _point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
            _hasRotation = descrNode.ContainsKey("rotation");
            _rotation = descrNode.GetFloat("rotation", 0f);
        }

        // PORTED_RVA: 0x4732fac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            TransportModel transport = player.Transport.TryGet<TransportModel>(_transportId);
            if (transport != null)
            {
                LocationModel location = (LocationModel)arguments.GetEntity("location");
                Vector3 position = _point.Generate(player, location, player.Character);
                float rotation = _hasRotation ? _rotation : transport.RotationProperty.Value.y;
                transport.ResetPosition(position, rotation);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
