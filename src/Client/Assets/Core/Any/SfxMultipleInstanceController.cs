// PORTED_CLASS: Assets.Core.Any.SfxMultipleInstanceController
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxMultipleInstanceController : SfxInstanceController
    {
        private readonly List<GameObject> _sfxInstances = new List<GameObject>();

        // PORTED_RVA: 0x5329f2c
        public override void Play(Transform parentTransform = null)
        {
            _currentSfx = CreateSfx(PrefabId, parentTransform);
            if (_currentSfx.Value.HasParticle)
            {
                _currentSfx.Value.ParticleSystem.Play(true);
            }

            _destructionDelayTimer = DestructionDelay;
            _sfxInstances.Add(_currentSfx.Value.Root);
        }

        // PORTED_RVA: 0x532a0c0
        public override void Stop(float time = 0f)
        {
            foreach (GameObject sfxInstance in _sfxInstances)
            {
                Destroy(sfxInstance, time);
            }

            _sfxInstances.Clear();
            base.Stop(time);
        }

        // PORTED_RVA: 0x532a268
        public override void Update()
        {
            if (AutoDestruction && _sfxInstances.Count != 0)
            {
                if (_destructionDelayTimer <= 0f)
                {
                    Stop();
                    return;
                }

                _destructionDelayTimer -= Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x532a300
        public SfxMultipleInstanceController()
        {
        }
    }
}
