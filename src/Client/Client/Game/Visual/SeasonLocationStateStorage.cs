// PORTED_CLASS: Client.Game.Visual.SeasonLocationStateStorage
using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Visual
{
    public static class SeasonLocationStateStorage
    {
        private static string _seasonId;
        private static readonly HashSet<SeasonPrefabStateAdapter> _seasonAdapters = new HashSet<SeasonPrefabStateAdapter>();

        // PORTED_RVA: 0x4ebf9ac
        public static void Register(SeasonPrefabStateAdapter seasonState)
        {
            _seasonAdapters.Add(seasonState);
            if (!string.IsNullOrEmpty(_seasonId))
            {
                seasonState.SetState(_seasonId);
            }
        }

        // PORTED_RVA: 0x4ebfacc
        public static void UnRegister(SeasonPrefabStateAdapter adapter)
        {
            _seasonAdapters.Remove(adapter);
        }

        // PORTED_RVA: 0x4ebfb4c
        public static void SetSeasonState(string seasonId)
        {
            _seasonId = seasonId;
            foreach (SeasonPrefabStateAdapter adapter in _seasonAdapters)
            {
                adapter.SetState(seasonId);
            }
        }

        // PORTED_RVA: 0x4ebfccc
        public static void ClearSeasonId()
        {
            _seasonId = string.Empty;
        }

        // PORTED_RVA: 0x4ebfd44
        public static void SetSeasonState(int index)
        {
            foreach (SeasonPrefabStateAdapter adapter in _seasonAdapters)
            {
                adapter.SetState(index);
            }
        }

        // PORTED_RVA: 0x4ebfefc
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _seasonId = null;
            _seasonAdapters.Clear();
        }
    }
}
