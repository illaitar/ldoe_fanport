// PORTED_CLASS: Assets.Core.Any.ParticlesDelaySetter
using UnityEngine;

namespace Assets.Core.Any
{
    public sealed class ParticlesDelaySetter : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem[] _particleSystems;

        // PORTED_RVA: 0x5323588
        public void SetDelay(float delayInSec)
        {
            if (_particleSystems == null)
            {
                return;
            }

            for (int i = 0; i < _particleSystems.Length; i++)
            {
                ParticleSystem.MainModule main = _particleSystems[i].main;
                main.startDelay = new ParticleSystem.MinMaxCurve(delayInSec);
            }
        }

        // PORTED_RVA: 0x5323634
        public ParticlesDelaySetter()
        {
        }
    }
}
