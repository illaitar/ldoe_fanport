// PORTED_CLASS: Assets.Core.Models.Companions.CompanionBody
using System.Collections.Generic;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionBody
    {
        private const string StealthSpeedStat = "stealth_speed_modifier";
        private int _level;
        private int _rank;
        private Dictionary<string, double> _levelStats;

        // PORTED_RVA: 0x608c8ec
        public CharacterModel Character { get; }

        // PORTED_RVA: 0x608c8f4
        // PORTED_RVA: 0x608c8fc
        public bool InParty { get; set; }

        // PORTED_RVA: 0x608c904
        public CompanionBody(CharacterModel character, bool inParty, int level, int rank)
        {
            Character = character;
            InParty = inParty;
            _level = level;
            _rank = rank;
            _levelStats = GetLevelStats(character);
        }

        // PORTED_RVA: 0x608cd88
        public static CharacterModel CreateCharacter(EntityContext context, CompanionDescription description, string weaponId, Player owner)
        {
            string avatarId = description.AvatarId;
            AvatarViewDescription avatarView = context.References.AvatarsView[avatarId];
            AvatarDescription avatar = context.References.Avatars[avatarId];
            Dictionary<string, object> initNode = new Dictionary<string, object>();
            CharacterModel character = new CharacterModel(avatarId, avatar, context, initNode);
            character.Init(avatarView.Name, context.Player.TsNow.Now, Random.Range(0, avatarView.PrefabsLocation.Count), null, owner, string.Empty);
            character.SetSerializable(false);
            if (!string.IsNullOrEmpty(weaponId))
            {
                character.SwitchDefaultWeapon(weaponId);
            }
            return character;
        }

        // PORTED_RVA: 0x608cff4
        public void ApplyLevel(int level, int rank)
        {
            if (_level == level && _rank == rank)
            {
                return;
            }
            _level = level;
            _rank = rank;
            Dictionary<string, double> newStats = GetLevelStats(Character);
            foreach (KeyValuePair<string, double> kvp in newStats)
            {
                if (_levelStats.TryGetValue(kvp.Key, out double oldValue) && kvp.Value != oldValue)
                {
                    IResource stat = Character.Stats[kvp.Key];
                    stat.AddAmount(kvp.Value - oldValue);
                }
            }
            _levelStats = newStats;
        }

        // PORTED_RVA: 0x608d338
        public void SyncStealth(CharacterModel player)
        {
            if (InParty && player.States["player_stealth"].Activated)
            {
                IResource companionStat = Character.Stats[StealthSpeedStat];
                IResource playerStat = player.Stats[StealthSpeedStat];
                companionStat.AddAmount(playerStat.GetAmount() - companionStat.GetAmount());
                Character.States.Activate("player_stealth");
                return;
            }
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x608c968
        private static Dictionary<string, double> GetLevelStats(CharacterModel character)
        {
            Dictionary<string, double> stats = new Dictionary<string, double>();
            foreach (KeyValuePair<string, IAmount> kvp in character.AvatarDescription.Stats)
            {
                if (kvp.Value is CompanionLevelStatAmount levelStat)
                {
                    stats[kvp.Key] = levelStat.Generate(character);
                }
            }
            return stats;
        }
    }
}
