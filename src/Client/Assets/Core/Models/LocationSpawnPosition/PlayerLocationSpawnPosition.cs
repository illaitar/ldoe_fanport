// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.PlayerLocationSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class PlayerLocationSpawnPosition : LocationSpawnPosition
    {
        // PORTED_RVA: 0x5cdb0a4
        public PlayerLocationSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cdb0a8
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            return player.Get<CharacterModel>("character").Position;
        }
    }
}
