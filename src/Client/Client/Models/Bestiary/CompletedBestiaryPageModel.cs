// PORTED_CLASS: Client.Models.Bestiary.CompletedBestiaryPageModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Client.Models.Bestiary
{
    public class CompletedBestiaryPageModel : IBestiaryPageModel, IModel, ISerializableObject
    {
        // PORTED_RVA: 0x4d8d8e8
        // PORTED_RVA: 0x4d8d984
        public event Action PageChanged;

        // PORTED_RVA: 0x4d8da20
        // PORTED_RVA: 0x4d8dad0
        public event Action<string> QuestAwarded;

        // PORTED_RVA: 0x4d8db80
        public bool IsSerializable => false;

        // PORTED_RVA: 0x4d8db88
        public BestiaryPageDescription Description { get; }

        // PORTED_RVA: 0x4d8a490
        public CompletedBestiaryPageModel(BestiaryPageDescription description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x4d8db90
        public bool IsAvailable()
        {
            return false;
        }

        // PORTED_RVA: 0x4d8db98
        public string GetLocalizedDescriptions()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x4d8dbb0
        public void Init()
        {
        }

        // PORTED_RVA: 0x4d8dbb4
        public void Dispose()
        {
        }

        // PORTED_RVA: 0x4d8dbb8
        public bool IsMainQuestActive()
        {
            return false;
        }

        // PORTED_RVA: 0x4d8dbc0
        public bool IsCompleted()
        {
            return true;
        }

        // PORTED_RVA: 0x4d8dbc8
        public bool IsAwarded(string questId)
        {
            return true;
        }

        // PORTED_RVA: 0x4d8dbd0
        public string GetLocalizedMainQuestDescription(GameManager manager)
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x4d8dbe8
        public void Activate()
        {
        }

        // PORTED_RVA: 0x4d8dbec
        public void Deactivate()
        {
        }

        // PORTED_RVA: 0x4d8dbf0
        public bool TryAwardQuestReward(string questId, GameManager manager)
        {
            return false;
        }

        // PORTED_RVA: 0x4d8dbf8
        public IEnumerable<BestiaryQuestInfo> GetSimpleQuests(GameManager manager)
        {
            yield break;
        }

        // PORTED_RVA: 0x4d8dc98
        public BestiaryQuestInfo GetMainQuest(GameManager manager)
        {
            return new BestiaryQuestInfo(null, new EmptyRewardInfo(), true);
        }

        // PORTED_RVA: 0x4d8dd20
        public int GetNotificationsCount()
        {
            return 0;
        }

        // PORTED_RVA: 0x4d8dd28
        public int GetRewardsCount()
        {
            return 0;
        }

        // PORTED_RVA: 0x4d8dd30
        public bool IsNew()
        {
            return false;
        }

        // PORTED_RVA: 0x4d8dd38
        public void SetViewed()
        {
        }

        // PORTED_RVA: 0x4d8dd3c
        public void PinBestiaryQuest(GameManager manager, string questId)
        {
        }

        // PORTED_RVA: 0x4d8dd40
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
