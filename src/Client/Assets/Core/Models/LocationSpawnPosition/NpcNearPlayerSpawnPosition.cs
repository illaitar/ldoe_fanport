// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.NpcNearPlayerSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.NPC.SupportModel;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class NpcNearPlayerSpawnPosition : LocationSpawnPosition
    {
        private readonly float _radius;

        // PORTED_RVA: 0x5cda870
        public NpcNearPlayerSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x5cda8e0
        public override Vector3 Generate(IEntity entity, IEntity location)
        {
            return SpawnNpcNearPlayerPoint.GetSpawnPoint(entity.Context.Player.Character.Position, _radius);
        }
    }
}
