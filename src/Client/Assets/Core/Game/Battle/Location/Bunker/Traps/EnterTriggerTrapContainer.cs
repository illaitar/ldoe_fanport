// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.EnterTriggerTrapContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class EnterTriggerTrapContainer : MonoBehaviour
    {
        public List<ParticleSystem> WorkEmitters = new List<ParticleSystem>();
        public string SoundEffect;
        public Transform SoundSource;

        // PORTED_RVA: 0x4b869cc
        public EnterTriggerTrapContainer()
        {
        }
    }
}
