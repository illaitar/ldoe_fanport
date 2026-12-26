// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Triggers.EnterTriggerController
using System.Collections;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Triggers
{
    public class EnterTriggerController : TriggerController
    {
        public bool IsPlayerTrigger;
        private Coroutine _coroutine;
        private ISoundUnit _sound;
        private bool _working;

        // PORTED_RVA: 0x4b85854
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _working = true;
            _coroutine = StartCoroutine(Process());
        }

        // PORTED_RVA: 0x4b858cc
        private IEnumerator Process()
        {
            while (true)
            {
                CheckState();
                yield return new WaitForSeconds(0.1f);
            }
        }

        // PORTED_RVA: 0x4b85960
        private void CheckState()
        {
            if (Requirement != null && Requirement.Check(Location) && _working)
            {
                StopProcess();
            }
        }

        // PORTED_RVA: 0x4b85c84
        private void StartProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Play();
            }
            foreach (GameObject workObject in Container.WorkObjects)
            {
                workObject.SetActive(true);
            }
            _working = true;
            StopSound();
            PlaySound();
        }

        // PORTED_RVA: 0x4b85a28
        private void StopProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Stop();
            }
            foreach (GameObject workObject in Container.WorkObjects)
            {
                workObject.SetActive(false);
            }
            _working = false;
            StopSound();
        }

        // PORTED_RVA: 0x4b85fa4
        private void PlaySound()
        {
            string soundEffect = Container.SoundEffect;
            Transform soundSource = Container.SoundSource;
            if (!string.IsNullOrEmpty(soundEffect) && !(soundSource == null))
            {
                _sound = Manager.SoundManager.PlaySound(soundEffect, soundSource, true, 0f);
            }
        }

        // PORTED_RVA: 0x4b85eec
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4b8606c
        private void OnTriggerEnter(Collider other)
        {
            if (!Inited)
            {
                return;
            }
            if (IsPlayerTrigger)
            {
                DoorTriggerController component = other.GetComponent<DoorTriggerController>();
                if (component == null || component.ControllerTag != "player" || component.CharacterController.IsDead)
                {
                    return;
                }
            }
            if (Requirement == null || !Requirement.Check(Location))
            {
                StartProcess();
            }
            if (_working)
            {
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4b86208
        public override void Dispose()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            _coroutine = null;
            StopProcess();
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4b86258
        public EnterTriggerController()
        {
        }
    }
}
