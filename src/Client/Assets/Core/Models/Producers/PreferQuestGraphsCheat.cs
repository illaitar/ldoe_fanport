// PORTED_CLASS: Assets.Core.Models.Producers.PreferQuestGraphsCheat
using UnityEngine;

namespace Assets.Core.Models.Producers
{
    public static class PreferQuestGraphsCheat
    {
        private const string PrefKey = "cheat.producer.prefer_quest_graphs";

        // PORTED_RVA: 0x5c8303c
        public static bool Load()
        {
            return false;
        }

        // PORTED_RVA: 0x5c83044
        public static void Save(bool value)
        {
            PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
