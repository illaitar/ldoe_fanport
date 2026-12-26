// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DragBoxReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DragBoxReward : Reward
    {
        private readonly string _boxId;
        private readonly Vector3 _position;
        private readonly double _rotation;
        private const string _posX = "pos_x";
        private const string _posY = "pos_y";
        private const string _posZ = "pos_z";

        // PORTED_RVA: 0x46e6274
        public DragBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _boxId = descrNode.GetString("box_id", "");
            _position = descrNode.GetVector3("position");
            _rotation = descrNode.GetDouble("rotation");
        }

        // PORTED_RVA: 0x46e6374
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            Vector3 position = arguments.ContainsKey(_posX) || arguments.ContainsKey(_posY) || arguments.ContainsKey(_posZ)
                ? new Vector3((float)arguments.GetDouble(_posX), (float)arguments.GetDouble(_posY), (float)arguments.GetDouble(_posZ))
                : _position;
            double rotation = arguments.GetDouble("rotation", _rotation);
            location.CreateDragBox(_boxId, position, new Vector3(0f, (float)rotation, 0f));
            return new EmptyRewardResult(Type);
        }
    }
}
