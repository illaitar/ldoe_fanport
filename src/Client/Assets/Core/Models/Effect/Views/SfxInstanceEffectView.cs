// PORTED_CLASS: Assets.Core.Models.Effect.Views.SfxInstanceEffectView
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.Effect.Views
{
    public class SfxInstanceEffectView : EffectViewBase<IEffect, SfxInstanceEffectViewDescription>
    {
        private GameObject _sfxInstance;
        private ParticleSystem _particleSystem;
        private readonly Transform _followTransform;
        private bool _disposed;
        private float _elapsedTimeAfterRemoveEffect;
        private bool _emissionStopped;

        // PORTED_RVA: 0x5df7d60
        public override bool CanBeRemovedRightNow => _particleSystem == null
            || !_particleSystem.isPlaying
            || _elapsedTimeAfterRemoveEffect >= ViewDescription.MaxPlayTimeAfterRemoveEffect;

        // PORTED_RVA: 0x5df7e00
        public SfxInstanceEffectView(SfxInstanceEffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
            _followTransform = CharacterController.CharacterContainer.DeathTransfrom;
            CreateInstance();
        }

        // PORTED_RVA: 0x5df7fe0
        private bool IsEffectActive()
        {
            return CharacterController.Model.Effects.EffectsData.Contains(Effect);
        }

        // PORTED_RVA: 0x5df7ea4
        private void CreateInstance()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.PrefabId);
            _sfxInstance = Object.Instantiate(prefab, CharacterController.CharacterContainer.Transfrom);
            _particleSystem = _sfxInstance.GetComponent<ParticleSystem>();
            UpdateSfxPosition();
            UpdateParticleSystemShape();
            UpdateLoop();
        }

        // PORTED_RVA: 0x5df81d0
        private void UpdateLoop()
        {
            if (ViewDescription.LoopWhileActive && _particleSystem != null)
            {
                ParticleSystem.MainModule main = _particleSystem.main;
                main.loop = true;
            }
        }

        // PORTED_RVA: 0x5df8274
        private void StopEmissionAfterRemoveEffect()
        {
            if (ViewDescription.LoopWhileActive && !_emissionStopped && _particleSystem != null && !IsEffectActive())
            {
                _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                _emissionStopped = true;
            }
        }

        // PORTED_RVA: 0x5df80cc
        private void UpdateParticleSystemShape()
        {
            if (ViewDescription.SkinnedMeshRendererShape && _particleSystem != null && CharacterController.CharacterContainer.MeshRenderer != null)
            {
                ParticleSystem.ShapeModule shape = _particleSystem.shape;
                shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
                shape.skinnedMeshRenderer = CharacterController.CharacterContainer.MeshRenderer;
            }
        }

        // PORTED_RVA: 0x5df804c
        private void UpdateSfxPosition()
        {
            if (!_disposed)
            {
                _sfxInstance.transform.position = _followTransform.position + ViewDescription.Offset;
            }
        }

        // PORTED_RVA: 0x5df8324
        private void UpdateElapsedTimeAfterRemoveEffect(float deltaTime)
        {
            if (!IsEffectActive())
            {
                _elapsedTimeAfterRemoveEffect += deltaTime;
            }
        }

        // PORTED_RVA: 0x5df8354
        public override void Update(float deltaTime)
        {
            UpdateSfxPosition();
            UpdateElapsedTimeAfterRemoveEffect(deltaTime);
            StopEmissionAfterRemoveEffect();
        }

        // PORTED_RVA: 0x5df8390
        public override void Dispose()
        {
            _disposed = true;
            if (_sfxInstance != null)
            {
                Object.Destroy(_sfxInstance);
                _sfxInstance = null;
            }
        }
    }
}
