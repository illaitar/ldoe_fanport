// PORTED_CLASS: Assets.Core.Game.Battle.Character.Npc.DormitoryTaskGiverNpcSpeechController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.SpeechHud;
using Assets.Core.Sync.TargetSystem.Views;
using Framework.Legacy.Core.Now;
using I2.Loc;
using LdoeClient.Models;
using LdoeClient.Models.Battle.Entities;
using Models.Model.DormitoryRent;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.Npc
{
    public class DormitoryTaskGiverNpcSpeechController : BaseNpcSpeechController
    {
        private readonly IDormitoryRent _dormitoryRent;
        private readonly INow _now;
        private readonly IPlayerEntityModel _player;
        private readonly IClientTagModel _playerTag;
        private readonly long _72h;
        private readonly long _48h;
        private readonly long _24h;
        private List<string>[] _phrases;
        private int[] _indices;

        protected override bool ShowCondition
        {
            // PORTED_RVA: 0x4bcce80
            get => !_player.IsMetro;
        }

        // PORTED_RVA: 0x4bcc13c
        public DormitoryTaskGiverNpcSpeechController(IDormitoryRent dormitoryRent, INow now, IPlayerEntityModel player, TargetFinderView playerUseFinder, TargetTriggerView targetTrigger, SpeechController speechController, IClientTagModel playerTag, Transform npcTransform, long cooldown, float duration)
            : base(playerUseFinder, targetTrigger, speechController, npcTransform, cooldown, duration, now)
        {
            _72h = 259200000L;
            _48h = 172800000L;
            _24h = 86400000L;
            _dormitoryRent = dormitoryRent;
            _now = now;
            _player = player;
            _playerTag = playerTag;
            PreparePhrases();
        }

        // PORTED_RVA: 0x4bcc1e8
        private void PreparePhrases()
        {
            _phrases = new List<string>[4];
            List<string> completePhrases = new List<string>(4)
            {
                string.Format(LocalizationManager.GetTermTranslation("sync_rent_bubble_complete_1"), _playerTag.Name),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_complete_2"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_complete_3"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_complete_4")
            };
            List<string> phrases24 = new List<string>(3)
            {
                LocalizationManager.GetTermTranslation("sync_rent_bubble_24_1"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_24_2"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_24_3")
            };
            List<string> phrases48 = new List<string>(2)
            {
                LocalizationManager.GetTermTranslation("sync_rent_bubble_48_1"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_48_2")
            };
            List<string> phrases72 = new List<string>(2)
            {
                LocalizationManager.GetTermTranslation("sync_rent_bubble_72_1"),
                LocalizationManager.GetTermTranslation("sync_rent_bubble_72_2")
            };
            _phrases[0] = completePhrases;
            _phrases[1] = phrases24;
            _phrases[2] = phrases48;
            _phrases[3] = phrases72;
            _indices = new int[4];
            _indices[0] = Random.Range(0, _phrases[0].Count);
            _indices[1] = Random.Range(0, _phrases[1].Count);
            _indices[2] = Random.Range(0, _phrases[2].Count);
            _indices[3] = Random.Range(0, _phrases[3].Count);
        }

        // PORTED_RVA: 0x4bccc54
        protected override string GetPhrase()
        {
            long remaining = _dormitoryRent.Ts - (long)_now.Get;
            int group = remaining > _72h ? 0 : (remaining < _24h ? 1 : (remaining < _48h ? 2 : 3));
            int index = _indices[group];
            string phrase = _phrases[group][index];
            _indices[group] = (index + 1) % _phrases[group].Count;
            return phrase;
        }
    }
}
