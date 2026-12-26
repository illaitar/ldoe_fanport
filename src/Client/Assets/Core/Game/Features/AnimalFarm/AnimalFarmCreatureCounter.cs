// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmCreatureCounter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public static class AnimalFarmCreatureCounter
    {
        // PORTED_RVA: 0x4869014
        public static AnimalFarmCreatureCount CountByAvatarIds(LocationModel location, HashSet<string> avatarIds)
        {
            if (location == null || avatarIds == null || avatarIds.Count == 0)
            {
                return default;
            }

            Characters characters = location.Get<Characters>("characters");
            if (characters == null)
            {
                return default;
            }

            int alive = 0;
            int dead = 0;
            foreach (CharacterModel character in characters)
            {
                string avatarId = character?.Description?.Id;
                if (string.IsNullOrEmpty(avatarId) || !avatarIds.Contains(avatarId))
                {
                    continue;
                }

                if (character.IsDead)
                {
                    dead++;
                }
                else
                {
                    alive++;
                }
            }

            return new AnimalFarmCreatureCount(alive, dead);
        }
    }
}
