// PORTED_CLASS: Assets.Core.Models.Pets.DogSpawnDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.LocationSpawnPosition;
using Extensions;

namespace Assets.Core.Models.Pets
{
    public class DogSpawnDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly ILocationSpawnPosition Position;
        public readonly float Rotation;
        public readonly string AvatarId;

        // PORTED_RVA: 0x5caf910
        public DogSpawnDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Position = BuildTypedDescription<ILocationSpawnPosition>(descrNode.GetNode("position"));
            Rotation = descrNode.GetFloat("rotation", 0f);
            AvatarId = descrNode.GetString("avatar", "");
        }
    }
}
