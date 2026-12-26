// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestLootObjectPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestLootObjectPointOfInterest : PointOfInterest
    {
        private readonly HashSet<string> _lootObjects;

        // PORTED_RVA: 0x46a95a0
        public ClosestLootObjectPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _lootObjects = descrNode.GetHashSetString("loot_objects");
        }

        // PORTED_RVA: 0x46a9638
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 result = Vector3.zero;
            float minSqrDist = float.MaxValue;
            LootObjectModel closest = null;
            foreach (LootObjectModel lootObject in location.LootObjects)
            {
                if (_lootObjects.Contains(lootObject.Id))
                {
                    float sqrDist = (owner.Position - lootObject.Position).sqrMagnitude;
                    if (sqrDist < minSqrDist)
                    {
                        minSqrDist = sqrDist;
                        closest = lootObject;
                    }
                }
            }

            if (closest != null)
            {
                Vector3 delta = closest.Position - owner.Position;
                float dist = delta.magnitude;
                Vector3 dir = delta.normalized;
                result = owner.Position + dir * (dist - closest.InitedRadius);
            }
            return result;
        }
    }
}
