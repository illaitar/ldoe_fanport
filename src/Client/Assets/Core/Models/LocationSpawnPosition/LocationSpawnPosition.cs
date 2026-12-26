// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.LocationSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public abstract class LocationSpawnPosition : ILocationSpawnPosition, ITyped
    {
        private readonly string _type;

        // PORTED_RVA: 0x5cda6a8
        public string Type => _type;

        // PORTED_RVA: 0x5cd9f14
        protected LocationSpawnPosition(IDictionary<string, object> descrNode)
        {
            _type = descrNode.GetString("type", "");
        }

        public abstract Vector3 Generate(IEntity player, IEntity location);
    }
}
