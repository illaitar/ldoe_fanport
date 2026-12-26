// PORTED_CLASS: Assets.Core.Models.Batlle.PlayerBattleModel
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using UnityEngine;

namespace Assets.Core.Models.Batlle
{
    public class PlayerBattleModel : IModel, ISerializableObject
    {
        public delegate void CharacterModelKillHandler(string enemyId, string weaponId, Vector3 sourcePosition);

        public CharacterModelKillHandler OnKill;
        private EntityContext _context;
        private const string KilledByNpc = "killed_by_npc";

        // PORTED_RVA: 0x5f38f8c
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5f38f94
        public PlayerBattleModel(EntityContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x5f38fc4
        public void CharacterDeath(CharacterModel character, IDeathReason deathReason, Vector3 position)
        {
            if (CheckKilledByPlayer(character, deathReason))
            {
                Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
                arguments.AddEntity("character", character);
                arguments.AddEntity("location", _context.Location);
                arguments.AddObject("weapon_inventory_stack_prepared", deathReason.LastHitWeaponStack);
                character.AvatarDescription.PlayerKillReward.Award(_context.Player, arguments);
                SendKillAnalytics(character, deathReason);
                if (OnKill != null)
                {
                    OnKill(character.AvatarDescription.Id, deathReason.LastHitWeaponId, position);
                }
                arguments.Release();
            }
            else if (CheckDamagedByPlayer(character))
            {
                SendKillAnalytics(character, deathReason);
            }
            else if (CheckKilledByNpc(character, deathReason))
            {
                SendKillAnalytics(character, KilledByNpc, GetKillTargetingValue(character, deathReason));
            }
        }

        // PORTED_RVA: 0x5f398b4
        private bool CheckDamagedByPlayer(CharacterModel character)
        {
            return !character.IsPlayerCreated && character.WasHitByPlayer;
        }

        // PORTED_RVA: 0x5f39360
        private bool CheckKilledByPlayer(CharacterModel character, IDeathReason deathReason)
        {
            if (character.IsPlayerCreated)
            {
                return false;
            }
            if (character.AvatarDescription.AnyDeathIsPlayerKill)
            {
                return true;
            }
            if (deathReason.LastHitCharacter == null)
            {
                return deathReason.HitSource != HitSource.Hunger
                    && deathReason.HitSource != HitSource.Thirst
                    && deathReason.HitSource != HitSource.Cold
                    && deathReason.HitSource != HitSource.Radiation
                    && deathReason.HitSource != HitSource.Enemy;
            }
            if (deathReason.LastHitCharacter.IsPlayerCreated)
            {
                return true;
            }
            return deathReason.LastHitCharacter.AvatarDescription.Tags.Contains("kill_as_player");
        }

        // PORTED_RVA: 0x5f398e0
        private bool CheckKilledByNpc(CharacterModel character, IDeathReason deathReason)
        {
            if (!character.IsPlayerCreated && deathReason.LastHitCharacter != null && !deathReason.LastHitCharacter.IsPlayerCreated)
            {
                return !deathReason.LastHitCharacter.AvatarDescription.Tags.Contains("kill_as_player");
            }
            return false;
        }

        // PORTED_RVA: 0x5f39864
        private void SendKillAnalytics(CharacterModel character, IDeathReason reason)
        {
            string weaponId = GetKillWeaponId(reason);
            int value = GetKillTargetingValue(character, reason);
            SendKillAnalytics(character, weaponId, value);
        }

        // PORTED_RVA: 0x5f39cc4
        private string GetKillWeaponId(IDeathReason reason)
        {
            if (!string.IsNullOrEmpty(reason.OverrideWeaponIdForAnalytic))
            {
                return reason.OverrideWeaponIdForAnalytic;
            }
            if (reason.LastHitCharacter != null && _context.References.Companions.TryGetByAvatar(reason.LastHitCharacter.AvatarDescription.Id, out var companion))
            {
                return companion.Id;
            }
            return reason.LastHitWeaponId ?? "undefined";
        }

        // PORTED_RVA: 0x5f39be4
        private void SendKillAnalytics(CharacterModel character, string weaponId, int value)
        {
            string action = _context.Location != null ? _context.Location.Id : string.Empty;
            _context.AnalyticsManager.CustomTrack(true, true, "kill", action, weaponId, value, character.AvatarDescription.Id);
        }

        // PORTED_RVA: 0x5f39ab4
        private int GetKillTargetingValue(CharacterModel character, IDeathReason reason)
        {
            if (reason.LastHitCharacter == null || !reason.LastHitCharacter.IsPlayerCreated)
            {
                return 2;
            }
            return character.LastHitIsManualSelected ? 1 : 0;
        }

        // PORTED_RVA: 0x5f39f64
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
