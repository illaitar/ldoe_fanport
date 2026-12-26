// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationLootObjectPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationLootObjectPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46add14
        public string LootObject { get; }

        // PORTED_RVA: 0x46add1c
        public bool OnlyLocked { get; }

        // PORTED_RVA: 0x46add24
        public bool SearchInLocationObjects { get; }

        // PORTED_RVA: 0x46add2c
        public LocationLootObjectPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LootObject = descrNode.GetString("loot_object", string.Empty);
            OnlyLocked = descrNode.GetBool("only_locked", false);
            SearchInLocationObjects = descrNode.GetBool("search_in_location_objects", false);
        }

        // PORTED_RVA: 0x46ade48
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            (LootObjectModel item, float distance) closest = (null, float.MaxValue);
            foreach (ILocationObject obj in GetObjects(location))
            {
                if (obj is LootObjectModel loot && loot.Id == LootObject && (!OnlyLocked || !loot.UnlockModel.IsUnlocked))
                {
                    float sqrDist = (player.Character.Position - loot.Position).sqrMagnitude;
                    if (sqrDist < closest.distance)
                    {
                        closest = (loot, sqrDist);
                    }
                }
            }
            return closest.item != null ? closest.item.Position : Vector3.one * float.MaxValue;
        }

        // PORTED_RVA: 0x46ae2dc
        private IEnumerable<ILocationObject> GetObjects(LocationModel location)
        {
            return SearchInLocationObjects ? (IEnumerable<ILocationObject>)location.LocationObjects : location.LootObjects;
        }
    }
}
