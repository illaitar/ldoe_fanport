// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TotemStructureController
using System;
using System.Collections;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class TotemStructureController : BuilderStructureControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController, IUsedStructureController
    {
        protected WorkbenchStructureContainer WorkbenchStructureContainer;
        private ISoundUnit _sound;
        private bool _fxStarted;
        private bool _init;
        private bool _updateInProcess;
        private ITimer _updateTimer;
        private Coroutine _fxCoroutine;

        // PORTED_RVA: 0x4c48c60
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c48dc0
        public ShredderBuilding ShredderBuilding { get; protected set; }

        // PORTED_RVA: 0x4c48dd0
        public ILocationObject LocationObject => ShredderBuilding;

        // PORTED_RVA: 0x4c48dd8
        public override Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c48df0
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c48e14
        public string ControllerTag => IsSiege ? "furniture" : GetTag("totem");

        // PORTED_RVA: 0x4c48e8c
        public Transform CachedTarget => Container.UseTransform;

        // PORTED_RVA: 0x4c48ea4
        public Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c48ebc
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c48ecc
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c49874
        public TotemStructureController()
        {
            _updateTimer = EmptyTimer.Instance;
        }

        // PORTED_RVA: 0x4c48ee4
        protected override void OnInit()
        {
            base.OnInit();
            WorkbenchStructureContainer = (WorkbenchStructureContainer)Container;
            _updateTimer = Manager.ModelView.Timers.BuildTimer(1.0, false);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c49054
        protected override async void OnAttach()
        {
            ShredderBuilding = (ShredderBuilding)Building;
            await ShredderBuilding.Workbench.Update();
            _init = true;
            StopFx();
        }

        // PORTED_RVA: 0x4c490fc
        public void OnEnable()
        {
            StopSound();
            _fxStarted = false;
        }

        // PORTED_RVA: 0x4c491cc
        private async void Update()
        {
            if (!_init || !_updateTimer.IsCompleted || _updateInProcess)
            {
                return;
            }

            _updateInProcess = true;
            _updateTimer.Restart();
            await ShredderBuilding.Workbench.Update();
            if (!ShredderBuilding.IsBroken && ShredderBuilding.Workbench.Working)
            {
                if (!_fxStarted)
                {
                    _fxStarted = true;
                    if (WorkbenchStructureContainer.WorkEffectsRepeatDelay <= 0f)
                    {
                        StartFx();
                        PlaySound();
                    }
                    else
                    {
                        _fxCoroutine = StartCoroutine(StartFxLoop());
                    }
                }
            }
            else if (_fxStarted)
            {
                StopFx();
                StopSound();
                StopFxLoop();
                _fxStarted = false;
            }

            _updateInProcess = false;
        }

        // PORTED_RVA: 0x4c49274
        private void StopFxLoop()
        {
            if (_fxCoroutine != null)
            {
                StopCoroutine(_fxCoroutine);
                _fxCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4c492a4
        private IEnumerator StartFxLoop()
        {
            while (_fxStarted)
            {
                StartFx();
                PlaySound();
                yield return new WaitUntil(() => WorkbenchStructureContainer.WorkEffects.All(particles => !particles.IsAlive(true)));
                yield return new WaitForSeconds(WorkbenchStructureContainer.WorkEffectsRepeatDelay);
            }
        }

        // PORTED_RVA: 0x4c49338
        private void PlaySound()
        {
            string soundName = Container is WorkbenchAnimatedStructureContainer animContainer
                ? animContainer.WorkSound
                : "sounds_other_fire";
#pragma warning disable 0618
            _sound = Manager.SoundManager.PlaySound(soundName, Container.Transform, true, false);
#pragma warning restore 0618
        }

        // PORTED_RVA: 0x4c49114
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4c4941c
        void IUsedStructureController.StartFx()
        {
            StartFx();
        }

        // PORTED_RVA: 0x4c495ac
        void IUsedStructureController.StopFx()
        {
            StopFx();
        }

        // PORTED_RVA: 0x4c495b0
        private void StopFx()
        {
            if (WorkbenchStructureContainer.WorkEffects.Count > 0)
            {
                foreach (var effect in WorkbenchStructureContainer.WorkEffects)
                {
                    effect.Stop();
                }
            }

            WorkbenchStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 0f);
        }

        // PORTED_RVA: 0x4c4973c
        public bool CheckUse(CharacterModel model = null)
        {
            return !IsSiege || !Building.IsBroken;
        }

        // PORTED_RVA: 0x4c49420
        private void StartFx()
        {
            if (WorkbenchStructureContainer.WorkEffects.Count > 0)
            {
                foreach (var effect in WorkbenchStructureContainer.WorkEffects)
                {
                    effect.Play();
                }
            }

            WorkbenchStructureContainer.DefaultMaterial.SetFloat("_EmitValue", 1f);
        }

        // PORTED_RVA: 0x4c497fc
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c4981c
        public override void Dispose()
        {
            IsInitialized = false;
            StopFx();
            StopSound();
            StopFxLoop();
            _init = false;
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }
    }
}
