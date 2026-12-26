// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.GlobalLocationSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class GlobalLocationSpawnPosition : LocationSpawnPosition
    {
        private readonly Vector3 _position;

        // PORTED_RVA: 0x5cda5d0
        public GlobalLocationSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            List<float> pos = descrNode.GetFloatList("position");
            _position = new Vector3(pos[0], pos[1], pos[2]);
        }

        // PORTED_RVA: 0x5cda69c
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            return _position;
        }
    }
}
