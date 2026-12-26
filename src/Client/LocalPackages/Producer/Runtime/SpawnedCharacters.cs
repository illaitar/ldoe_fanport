// PORTED_CLASS: LocalPackages.Producer.Runtime.SpawnedCharacters
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;

namespace LocalPackages.Producer.Runtime
{
    internal static class SpawnedCharacters
    {
        // PORTED_RVA: 0x5f1a440
        public static bool IsAlive(SpawnedEntity spawn)
        {
            CharacterModel character = Resolve(spawn);
            return character != null && !character.IsDead;
        }

        // PORTED_RVA: 0x5f1a4fc
        public static void Remove(SpawnedEntity spawn)
        {
            CharacterModel character = Resolve(spawn);
            if (character == null || character.IsDead)
                return;

            if (spawn.Location.Characters.TryGetIndex(character, out string index))
                spawn.Location.Characters.RemoveItem(index);
        }

        // PORTED_RVA: 0x5f1a560
        public static void RemoveWithCorpse(SpawnedEntity spawn)
        {
            CharacterModel character = Resolve(spawn);
            if (character == null)
                return;

            if (spawn.Location.Characters.TryGetIndex(character, out string index))
                spawn.Location.Characters.RemoveItem(index);
        }

        // PORTED_RVA: 0x5f1a474
        private static CharacterModel Resolve(SpawnedEntity spawn)
        {
            if (spawn == null || spawn.Location == null || string.IsNullOrEmpty(spawn.Uid))
                return null;

            return spawn.Location.Characters.GetItem(spawn.Uid);
        }
    }
}
