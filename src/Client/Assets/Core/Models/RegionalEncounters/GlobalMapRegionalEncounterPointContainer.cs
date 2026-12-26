// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapRegionalEncounterPointContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Models.RegionalEncounters
{
    public class GlobalMapRegionalEncounterPointContainer : CachedGlobalMapPointContainer
    {
        [SerializeField]
        private StateElementBase _rarityState;

        // PORTED_RVA: 0x5e1d940
        public void SetRarityState(RegionalEncounterInfoDescription.RarityState state)
        {
            if (_rarityState != null)
            {
                _rarityState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x5e1b294
        public GlobalMapRegionalEncounterPointContainer()
        {
        }
    }
}
