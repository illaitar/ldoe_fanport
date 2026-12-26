// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.NearPlayerSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class NearPlayerSpawnPosition : LocationSpawnPosition
    {
        private readonly float _radius;

        // PORTED_RVA: 0x5cda6b0
        public NearPlayerSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x5cda720
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            Vector3 position = player.Get<CharacterModel>("character").Position;
            Vector2 dir = Random.insideUnitCircle.normalized;
            return position + new Vector3(dir.x, 0f, dir.y) * _radius;
        }
    }
}
