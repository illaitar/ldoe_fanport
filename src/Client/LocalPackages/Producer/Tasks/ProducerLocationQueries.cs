// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerLocationQueries
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerLocationQueries
    {
        // PORTED_RVA: 0x47aae2c
        private static readonly HashSet<LocationObjectModel> NoObjects = new HashSet<LocationObjectModel>();

        // PORTED_RVA: 0x4796028
        public static HashSet<LocationObjectModel> ObjectsWithId(LocationModel location, string locationObjectId)
        {
            if (location == null || string.IsNullOrEmpty(locationObjectId))
            {
                return NoObjects;
            }

            IEnumerable<LocationObjectModel> raw = location.LocationObjects.ForEach(locationObjectId);
            if (raw is HashSet<LocationObjectModel> set)
            {
                return set;
            }

            if (raw is ICollection<LocationObjectModel> collection && collection.Count == 0)
            {
                return NoObjects;
            }

            return new HashSet<LocationObjectModel>(raw);
        }

        // PORTED_RVA: 0x47a9f04
        public static Dictionary<string, CharacterModel>.ValueCollection CharactersOf(LocationModel location)
        {
            return location == null ? null : location.Characters.Values as Dictionary<string, CharacterModel>.ValueCollection;
        }
    }
}
