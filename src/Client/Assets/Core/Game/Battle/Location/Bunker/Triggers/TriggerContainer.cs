// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Triggers.TriggerContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Triggers
{
    public class TriggerContainer : MonoBehaviour
    {
        public List<GameObject> WorkObjects = new List<GameObject>();
        public List<ParticleSystem> WorkEmitters = new List<ParticleSystem>();
        public string SoundEffect;
        public Transform SoundSource;

        // PORTED_RVA: 0x4b86810
        public TriggerContainer()
        {
        }
    }
}
