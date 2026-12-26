// PORTED_CLASS: Assets.Core.Models.Characters.StatsCalculatorHelper
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.Characters
{
    public static class StatsCalculatorHelper
    {
        // PORTED_RVA: 0x5e4c59c
        public static float GetAttackRange(CharacterModel character, IArguments arguments)
        {
            return character.Context.References.WeaponStatAmounts["attack_range"].Generate(character.Context.Player, character.Weapon, character.WeaponStack, arguments);
        }

        // PORTED_RVA: 0x5e4c6e0
        public static float GetAttackSpeedModifier(CharacterModel character, WeaponDescription weaponDescription, IInventoryStack weaponStack, IArguments arguments)
        {
            float modifier = character.Context.References.WeaponStatAmounts["attack_speed"].Generate(character.Context.Player, weaponDescription, weaponStack, arguments);
            return (float)(character.Stats["attack_speed_modifier"].GetAmount() * modifier);
        }

        // PORTED_RVA: 0x5e4c938
        public static float GetAttackSpeedCalculated(CharacterModel character)
        {
            WeaponDescription weaponDescription = character.Weapon;
            float modifier = character.Context.References.WeaponStatAmounts["attack_speed"].Generate(character.Context.Player, weaponDescription, character.WeaponStack, null);
            double attackSpeedModifier = character.Stats["attack_speed_modifier"].GetAmount();
            double totalModifier = attackSpeedModifier * modifier;
            return 1f / (weaponDescription.AttackDamageTime / (float)totalModifier + weaponDescription.AttackEndingTime / (float)totalModifier);
        }

        // PORTED_RVA: 0x5e4cbc8
        public static float GetWeaponDamage(IEntity entity, WeaponDescription weaponDescription, IInventoryStack weaponStack, IArguments arguments)
        {
            return entity.Context.References.WeaponStatAmounts["damage"].Generate(entity, weaponDescription, weaponStack, arguments);
        }

        // PORTED_RVA: 0x5e4cd44
        public static float GetWeaponDamageWithModifier(IEntity entity, WeaponDescription weaponDescription, float weaponDamage, IArguments arguments)
        {
            ICharacterImpactModifierDescription[] modifiers = weaponDescription.Modifiers;
            for (int i = 0; i < modifiers.Length; i++)
            {
                weaponDamage = (float)modifiers[i].ApplyModifier(weaponDamage, entity, arguments);
            }
            return weaponDamage;
        }

        // PORTED_RVA: 0x5e4ce5c
        public static int GetWeaponDamageInt(IEntity entity, WeaponDescription weaponDescription, IInventoryStack weaponStack, IArguments arguments)
        {
            return (int)Math.Round(GetWeaponDamage(entity, weaponDescription, weaponStack, arguments));
        }

        // PORTED_RVA: 0x5e4cf3c
        public static int CalculateWeaponDamageWithModifierInt(CharacterModel character)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = GetWeaponAttackArguments(character);
            WeaponDescription weaponDescription = character.Weapon;
            float weaponDamage = GetWeaponDamage(character, weaponDescription, character.WeaponStack, arguments);
            float damageWithModifier = GetWeaponDamageWithModifier(character, weaponDescription, weaponDamage, arguments);
            return (int)Math.Round(damageWithModifier, MidpointRounding.AwayFromZero);
        }

        // PORTED_RVA: 0x5e4d028
        public static global::Assets.Core.Models.Arguments.Arguments GetWeaponAttackArguments(CharacterModel character, CharacterModel target = null)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("player", character.Context.Player);
            arguments.AddEntity("character", character);
            arguments.AddEntity("target", target);
            arguments.AddEntity("location", character.Context.Location);
            ResourceCollection resources = character.Context.Player.Get<ResourceCollection>("resources");
            arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
            arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
            arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
            return arguments;
        }

        // PORTED_RVA: 0x5e4d2d4
        public static int GetMoveSpeed(CharacterModel character)
        {
            double speedModifier = character.SpeedModifier.GetAmount();
            return (int)Math.Round(character.AvatarDescription.MoveSpeed * (float)speedModifier * character.GetMaximumMoveBlend() * 10f);
        }

        // PORTED_RVA: 0x5e4d384
        public static int GetMoveSpeedBySpeedModifier(CharacterModel character, double speedModifier)
        {
            return (int)Math.Round(character.AvatarDescription.MoveSpeed * (float)speedModifier * character.GetMaximumMoveBlend() * 10f);
        }
    }
}
