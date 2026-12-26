// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.SpeedTrapController
using System.Collections;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class SpeedTrapController : TypedTrapControllerBase<SpeedTrapDescription>
    {
        public SpeedTrapContainer Container;
        private Coroutine _soundCoroutine;
        private bool _working;

        // PORTED_RVA: 0x4b8a03c
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            base.Init(manager, battleController, location, trapDescription, requirementId);
            StartProcess();
        }

        // PORTED_RVA: 0x4b8a21c
        private IEnumerator SoundProcess()
        {
            string soundEffect = Container.SoundEffect;
            Transform soundSource = Container.SoundSource;
            if (string.IsNullOrEmpty(soundEffect) || soundSource == null)
            {
                yield break;
            }
            float num = (float)Manager.References.AudioViews[soundEffect].Length;
            while (true)
            {
                if (_working)
                {
                    Manager.SoundManager.PlaySound(soundEffect, soundSource, true, true);
                    double num2 = 0.0;
                    while (num2 <= (double)num)
                    {
                        num2 += (double)Time.deltaTime;
                        yield return new WaitForEndOfFrame();
                    }
                }
                else
                {
                    yield return null;
                }
            }
        }

        // PORTED_RVA: 0x4b8a2b0
        private void StopProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Stop();
            }
            _working = false;
            DisposeSoundProcess();
        }

        // PORTED_RVA: 0x4b8a0cc
        private void StartProcess()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Play();
            }
            _working = true;
            StartSoundProcess();
        }

        // PORTED_RVA: 0x4b8a428
        private void StartSoundProcess()
        {
            DisposeSoundProcess();
            _soundCoroutine = StartCoroutine(SoundProcess());
        }

        // PORTED_RVA: 0x4b8a3fc
        private void DisposeSoundProcess()
        {
            if (_soundCoroutine != null)
            {
                StopCoroutine(_soundCoroutine);
            }
            _soundCoroutine = null;
        }

        // PORTED_RVA: 0x4b8a460
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (CheckOnTrigger(component))
            {
                component.CharacterController.SetSpeedTrapState(true, (float)Description.SlowSpeed.Generate(Manager.Player));
            }
        }

        // PORTED_RVA: 0x4b8a5a4
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (CheckOnTrigger(component))
            {
                component.CharacterController.SetSpeedTrapState(false, (float)Description.SlowSpeed.Generate(Manager.Player));
            }
        }

        // PORTED_RVA: 0x4b8a6e8
        public override void Dispose()
        {
            StopProcess();
        }

        // PORTED_RVA: 0x4b8a6ec
        public SpeedTrapController()
        {
        }
    }
}
