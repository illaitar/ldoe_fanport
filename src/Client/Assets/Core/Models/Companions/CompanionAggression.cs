// PORTED_CLASS: Assets.Core.Models.Companions.CompanionAggression
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Companions
{
    public static class CompanionAggression
    {
        // PORTED_RVA: 0x608b05c
        public static CharacterModel GetLastHitAggressionCharacter(this CharacterModel victim)
        {
            CharacterModel attacker = victim.LastHitCharacter;
            if (attacker != null)
            {
                Player player = victim.Context?.Player;
                if (player == null)
                {
                    if (IsPartyCompanion(attacker, null))
                    {
                        return victim.Context.Player.Character;
                    }
                }
                else if (attacker != player.Character && IsPartyCompanion(attacker, player.Companions))
                {
                    attacker = player.Character;
                }
            }
            return attacker;
        }

        // PORTED_RVA: 0x608b0dc
        public static bool IsPartyCompanion(CharacterModel character, CompanionService companions)
        {
            if (character == null || companions == null || character.AvatarDescription == null)
            {
                return false;
            }
            if (!companions.Description.TryGetByAvatar(character.AvatarDescription.Id, out CompanionDescription description))
            {
                return false;
            }
            if (!companions.IsInParty(description.Id))
            {
                return false;
            }
            return companions.Spawner.TryGetBody(description.Id, out CharacterModel body) && body == character;
        }
    }
}
