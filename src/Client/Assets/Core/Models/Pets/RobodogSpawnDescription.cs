// PORTED_CLASS: Assets.Core.Models.Pets.RobodogSpawnDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.LocationSpawnPosition;
using Extensions;

namespace Assets.Core.Models.Pets
{
    public class RobodogSpawnDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly ILocationSpawnPosition Position;
        public readonly float Rotation;
        public readonly string AvatarId;
        public readonly string BehaviourId;
        public readonly string FollowBehaviourId;

        // PORTED_RVA: 0x5cb873c
        public RobodogSpawnDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Position = BuildTypedDescription<ILocationSpawnPosition>(descrNode.GetNode("position"));
            Rotation = descrNode.GetFloat("rotation", 0f);
            AvatarId = descrNode.GetString("avatar", "");
            BehaviourId = descrNode.GetString("behaviour", "");
            FollowBehaviourId = descrNode.GetString("follow_behaviour", "");
        }
    }
}
