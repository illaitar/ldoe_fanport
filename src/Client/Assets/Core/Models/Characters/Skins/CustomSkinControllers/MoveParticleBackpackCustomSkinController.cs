// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.MoveParticleBackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class MoveParticleBackpackCustomSkinController : BackpackCustomSkinController
    {
        private ParticleBackpackContainer _backPackContainer;
        private ParticleSystem _particles;
        private double _lastPlayTs;
        private double _interval;

        // PORTED_RVA: 0x5e5913c
        public MoveParticleBackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e5896c
        protected override void OnInit()
        {
            IDictionary<string, object> customSettings = Skin.ViewDescription.CustomSettings;
            string prefabName = customSettings.GetString("prefab", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabName);
            Vector3 positionOffset = customSettings.GetVector3("position_offset");
            Vector3 rotationOffset = customSettings.GetVector3("rotation_offset");
            float scale = Skin.ViewDescription.GetScale(_backpackCell);
            _interval = customSettings.GetDouble("interval", 0.0);
            CreateBackpack(prefab, positionOffset, rotationOffset, scale);
            Attach();
        }

        // PORTED_RVA: 0x5e58c18
        private void CreateBackpack(GameObject prefab, Vector3 positionOffset, Vector3 rotationOffset, float scale)
        {
            GameObject instance = Object.Instantiate(prefab, _character.CharacterContainer.AnimatorController.CustomBackpackTransform);
            _backPackContainer = instance.GetComponent<ParticleBackpackContainer>();
            _backPackContainer.Transform.localPosition += positionOffset;
            _backPackContainer.Transform.localRotation = Quaternion.Euler(rotationOffset);
            _backPackContainer.Transform.localScale = Vector3.one * scale;
            _particles = _backPackContainer.ParticleSystem;
            _particles.Stop();
        }

        // PORTED_RVA: 0x5e58e34
        private void Attach()
        {
            _character.Model.OnChangePosition += OnChangePosition;
        }

        // PORTED_RVA: 0x5e58ec4
        private void OnChangePosition(Vector3 arg1, Vector3 arg2, bool arg3, bool arg4)
        {
            TryToPlayParticles();
        }

        // PORTED_RVA: 0x5e58ec8
        private void TryToPlayParticles()
        {
            double now = _manager.TsNow.Now;
            if (now - _lastPlayTs >= _interval)
            {
                _lastPlayTs = now;
                _particles.Play(true);
            }
        }

        // PORTED_RVA: 0x5e59018
        private void Detach()
        {
            _character.Model.OnChangePosition -= OnChangePosition;
        }

        // PORTED_RVA: 0x5e590a8
        protected override void OnDispose()
        {
            Detach();
            _backPackContainer.ParticleSystem.Stop();
            Object.Destroy(_backPackContainer.gameObject);
        }
    }
}
