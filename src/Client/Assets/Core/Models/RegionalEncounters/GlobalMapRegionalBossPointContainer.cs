// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapRegionalBossPointContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.TimerView.View;
using UnityEngine;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class GlobalMapRegionalBossPointContainer : GlobalMapRegionalEncounterPointContainer
    {
        [SerializeField]
        private TimerView _endOfCycleTimerView;

        [SerializeField]
        private StateElementBase _bossState;

        public ITimerView EndOfCycleTimerView
        {
            // PORTED_RVA: 0x5e1b268
            get => _endOfCycleTimerView;
        }

        // PORTED_RVA: 0x5e1b270
        public void SetBossState(RegionalEncountersModel.BossState state)
        {
            _bossState.State = (int)state;
        }

        // PORTED_RVA: 0x5e1b28c
        public GlobalMapRegionalBossPointContainer()
        {
        }
    }
}
