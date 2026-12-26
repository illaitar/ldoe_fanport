// PORTED_CLASS: Assets.Core.Any.RandomSfxController
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any
{
    public class RandomSfxController : SfxController
    {
        public List<ParticleSystem> AdditionalParticles;
        private List<ParticleSystem> _allParticles = new List<ParticleSystem>();

        // PORTED_RVA: 0x5323e6c
        protected override void OnAwake()
        {
            _allParticles = new List<ParticleSystem>(AdditionalParticles);
            _allParticles.Add(Particles);
        }

        // PORTED_RVA: 0x5323f70
        protected override void StartParticles()
        {
            _allParticles[Random.Range(0, _allParticles.Count)].Play(true);
        }

        // PORTED_RVA: 0x5323ffc
        public override void StopParticles()
        {
            for (int i = 0; i < _allParticles.Count; i++)
            {
                _allParticles[i].Stop(true);
            }
        }

        // PORTED_RVA: 0x532408c
        public RandomSfxController()
        {
        }
    }
}
