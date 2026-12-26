// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.TrapWithCooldownContainer
using System.Collections;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class TrapWithCooldownContainer : LyingObjectContainer, ILocationFloatDataItemObjectContainer, ILyingObjectTriggerContainer
    {
        public SphereCollider[] CheckDistanceColliders;
        public ParticleSystem Particle;
        [Space]
        public string ActivateSound;
        private float _cooldown;
        private bool _activ;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4afbd90
        public void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out DoorTriggerController controller))
            {
                bool skip = controller.CharacterModel != null
                    ? controller.CharacterModel.IsCompanion
                    : controller.ControllerTag == "player";
                if (!skip && !_activ)
                {
                    PlaySound();
                    _activ = true;
                    StartCoroutine(CooldownCounter(true));
                    Particle.Play();
                }
            }
        }

        // PORTED_RVA: 0x4afc07c
        public void InitLocationFloatDataItem(float value)
        {
            _cooldown = value;
        }

        // PORTED_RVA: 0x4afc084
        public void UpdateLocationFloatDataItem(float oldValue, float newValue)
        {
        }

        // PORTED_RVA: 0x4afbffc
        private IEnumerator CooldownCounter(bool activate)
        {
            yield return new WaitForSeconds(_cooldown * 0.5f);
            MoveTrigger(activate);
        }

        // PORTED_RVA: 0x4afc0b0
        private void MoveTrigger(bool activated)
        {
            float y = activated ? -50f : 0f;
            for (int i = 0; i < CheckDistanceColliders.Length; i++)
            {
                CheckDistanceColliders[i].center = new Vector3(0f, y, 0f);
            }
            _activ = activated;
            if (activated)
            {
                StartCoroutine(CooldownCounter(false));
            }
        }

        // PORTED_RVA: 0x4afbe88
        private void PlaySound()
        {
            StopSound();
            if (!string.IsNullOrEmpty(ActivateSound))
            {
                _sound = ViewContext.SoundManager.PlaySound(ActivateSound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4afc180
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4afc22c
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4afc230
        public void InitTrigger(bool state)
        {
            SetCollidersState(state);
        }

        // PORTED_RVA: 0x4afc2a4
        public void UpdateTrigger(bool state)
        {
            SetCollidersState(state);
        }

        // PORTED_RVA: 0x4afc234
        private void SetCollidersState(bool state)
        {
            for (int i = 0; i < CheckDistanceColliders.Length; i++)
            {
                CheckDistanceColliders[i].enabled = !state;
            }
        }

        // PORTED_RVA: 0x4afc2a8
        public TrapWithCooldownContainer()
        {
            ActivateSound = "sounds_zombie_pod_gas_attack";
        }
    }
}
