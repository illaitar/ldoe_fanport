// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.PeriodTrapDamageContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class PeriodTrapDamageContainer : MonoBehaviour
    {
        public List<ParticleSystem> WorkEmitters = new List<ParticleSystem>();
        public string SoundEffect;
        public Transform SoundSource;

        // PORTED_RVA: 0x4b8847c
        public PeriodTrapDamageContainer()
        {
        }
    }
}
