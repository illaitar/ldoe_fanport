// PORTED_CLASS: Assets.Core.Models.Companions.CompanionMovementSpeed
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Runtime;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public static class CompanionMovementSpeed
    {
        // PORTED_RVA: 0x4503224
        public static Func<AvatarMoveSpeed> TryCreateProvider(CharacterModel character, IProducerContext context)
        {
            CompanionService companions = context?.EntityContext?.Player?.Companions;
            if (companions == null)
            {
                return null;
            }
            if (!companions.Description.TryGetByAvatar(character.AvatarDescription.Id, out CompanionDescription description))
            {
                return null;
            }
            if (!description.HasStat(CompanionService.CombatMoveSpeedStat))
            {
                return null;
            }
            if (!companions.IsInParty(description.Id))
            {
                return null;
            }
            if (!companions.Spawner.TryGetBody(description.Id, out CharacterModel body) || body != character)
            {
                return null;
            }
            return () => Read(character, context, companions, description.Id);
        }

        // PORTED_RVA: 0x45034ec
        public static AvatarMoveSpeed Calculate(float ownSpeed, float ownSpeedModifier, float playerSpeed, float playerDpadSpeed, bool inCombat, float combatSpeed, float playerMaximumMoveBlend = 1f, float ownMaximumMoveBlend = 1f)
        {
            if (ownSpeed <= 0f)
            {
                return new AvatarMoveSpeed(0f, 0f);
            }
            if (inCombat)
            {
                return new AvatarMoveSpeed(Mathf.Max(0f, ownSpeedModifier * combatSpeed), 1f);
            }
            float maxBlend = Mathf.Max(playerMaximumMoveBlend, ownMaximumMoveBlend);
            if (maxBlend <= 0f)
            {
                return new AvatarMoveSpeed(0f, 0f);
            }
            float effectiveDpad = playerDpadSpeed > 0f ? playerDpadSpeed : playerMaximumMoveBlend;
            float targetSpeed = Mathf.Max(0f, effectiveDpad * playerSpeed / maxBlend);
            float finalSpeed = Mathf.Max(ownSpeed, targetSpeed);
            return new AvatarMoveSpeed(finalSpeed, targetSpeed / finalSpeed);
        }

        // PORTED_RVA: 0x450357c
        private static AvatarMoveSpeed Read(CharacterModel character, IProducerContext context, CompanionService companions, string companionId)
        {
            float ownSpeedModifier = (float)character.SpeedModifier.GetAmount();
            float ownSpeed = character.AvatarDescription.MoveSpeed * ownSpeedModifier;
            CharacterModel player = context.EntityContext.Player.Character;
            if (!companions.IsInParty(companionId) || !ProducerAvatars.IsAlive(player))
            {
                return new AvatarMoveSpeed(ownSpeed, 1f);
            }
            bool inCombat = IsCompanionInCombat(character, context, companions, companionId) || IsPlayerInCombat(player, context);
            float playerSpeed = player.AvatarDescription.MoveSpeed * (float)player.SpeedModifier.GetAmount();
            float combatSpeed = (float)companions.GetLevelStat(companionId, CompanionService.CombatMoveSpeedStat);
            return Calculate(
                ownSpeed,
                ownSpeedModifier,
                playerSpeed,
                player.CurrentDpadSpeed,
                inCombat,
                combatSpeed,
                player.GetMaximumMoveBlend(),
                character.GetMaximumMoveBlend());
        }

        // PORTED_RVA: 0x45038d4
        private static bool IsCompanionInCombat(CharacterModel character, IProducerContext context, CompanionService companions, string companionId)
        {
            if (companions.GetMode(companionId) != CompanionService.AggressiveMode || companions.IsExhausted(companionId))
            {
                return false;
            }
            CharacterModel target = ProducerAvatarPerception.TargetCharacter(context, character);
            return target != null && !target.IsDead && !target.IsDisposed;
        }

        // PORTED_RVA: 0x450398c
        private static bool IsPlayerInCombat(CharacterModel player, IProducerContext context)
        {
            if (!player.States["attacking"].Activated)
            {
                return false;
            }
            LocationModel location = context.Location;
            if (location?.Actions == null)
            {
                return false;
            }
            foreach (ILocationAction action in location.Actions)
            {
                if (action is IWeaponAttackLocationAction attack
                    && ProducerAvatars.IsRunning(action)
                    && attack.Character == player
                    && attack.Target != null)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
