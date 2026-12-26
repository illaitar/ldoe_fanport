// PORTED_CLASS: Assets.Core.Models.Analytics.RadioDefence.RadioDefenceDamageSourceClassifier
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Weapon;
using Client.Models.References;

namespace Assets.Core.Models.Analytics.RadioDefence
{
    public static class RadioDefenceDamageSourceClassifier
    {
        private const string TurretTag = "turret";
        private const string TrapType = "trap";
        private const string TurretType = "turret";

        // PORTED_RVA: 0x5f4bd30
        public static RadioDefenceSourceClassification Classify(CharacterModel victim, ICollection<CharacterModel> runEnemies, RadioDefenceStatsAnalyticsDescription description, References references, out RadioDefenceDamageSource source)
        {
            CharacterModel attacker = victim.LastHitCharacter;
            WeaponDescription lastWeapon = victim.LastWeapon;
            if (lastWeapon != null)
            {
                if (description.EventStructureWeapons.Contains(lastWeapon.Id))
                {
                    source = RadioDefenceDamageSource.EventTraps;
                    return RadioDefenceSourceClassification.Known;
                }
                if (description.TurretWeapons.Contains(lastWeapon.Id))
                {
                    source = RadioDefenceDamageSource.Turret;
                    return RadioDefenceSourceClassification.Known;
                }
            }
            if (attacker == null)
            {
                return ClassifyStructure(victim.LastHitOverrideWeaponId, description, references, out source);
            }
            return ClassifyAttacker(attacker, runEnemies, references, out source);
        }

        // PORTED_RVA: 0x5f4be68
        private static RadioDefenceSourceClassification ClassifyAttacker(CharacterModel attacker, ICollection<CharacterModel> runEnemies, References references, out RadioDefenceDamageSource source)
        {
            if (runEnemies.Contains(attacker))
            {
                source = RadioDefenceDamageSource.Player;
                return RadioDefenceSourceClassification.Ignored;
            }
            if (references.Companions.TryGetByAvatar(attacker.AvatarDescription.Id, out CompanionDescription _))
            {
                source = RadioDefenceDamageSource.Companion;
                return RadioDefenceSourceClassification.Known;
            }
            HashSet<string> tags = attacker.AvatarDescription.Tags;
            if (tags.Contains(TurretTag))
            {
                source = RadioDefenceDamageSource.Turret;
                return RadioDefenceSourceClassification.Known;
            }
            if (attacker.IsPlayerCreated || tags.Contains("kill_as_player"))
            {
                source = RadioDefenceDamageSource.Player;
            }
            else
            {
                source = RadioDefenceDamageSource.Npc;
            }
            return RadioDefenceSourceClassification.Known;
        }

        // PORTED_RVA: 0x5f4c008
        private static RadioDefenceSourceClassification ClassifyStructure(string structureId, RadioDefenceStatsAnalyticsDescription description, References references, out RadioDefenceDamageSource source)
        {
            if (string.IsNullOrEmpty(structureId))
            {
                source = RadioDefenceDamageSource.Player;
                return RadioDefenceSourceClassification.Unknown;
            }
            if (description.EventStructureIds.Contains(structureId))
            {
                source = RadioDefenceDamageSource.EventTraps;
                return RadioDefenceSourceClassification.Known;
            }
            if (references.BuilderFurnitures.TryGetValue(structureId, out IFurnitureBuildingDescription building)
                && IsDefensiveStructure(building.Type))
            {
                source = RadioDefenceDamageSource.Traps;
                return RadioDefenceSourceClassification.Known;
            }
            source = RadioDefenceDamageSource.Furniture;
            return RadioDefenceSourceClassification.Known;
        }

        // PORTED_RVA: 0x5f4c178
        public static bool IsDefensiveStructure(string buildingType)
        {
            return buildingType == TrapType || buildingType == TurretType;
        }

        // PORTED_RVA: 0x5f4c1fc
        public static bool IsRunEnemy(CharacterModel character)
        {
            if (!character.IsPlayerCreated && character.Attitude != Attitude.Friendly)
            {
                HashSet<string> tags = character.AvatarDescription.Tags;
                if (!tags.Contains("kill_as_player"))
                {
                    return !tags.Contains(TurretTag);
                }
            }
            return false;
        }
    }
}
