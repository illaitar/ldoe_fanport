// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.AutoParticleBackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class AutoParticleBackpackCustomSkinController : BackpackCustomSkinController
    {
        private ParticleBackpackContainer _backPackContainer;
        private ParticleSystem _particles;

        // PORTED_RVA: 0x5e56ca0
        public AutoParticleBackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e5678c
        protected override void OnInit()
        {
            IDictionary<string, object> customSettings = Skin.ViewDescription.CustomSettings;
            string prefabName = customSettings.GetString("prefab", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabName);
            Vector3 positionOffset = customSettings.GetVector3("position_offset");
            Vector3 rotationOffset = customSettings.GetVector3("rotation_offset");
            float scale = Skin.ViewDescription.GetScale(_backpackCell);
            CreateBackpack(prefab, positionOffset, rotationOffset, scale);
        }

        // PORTED_RVA: 0x5e569f8
        private void CreateBackpack(GameObject prefab, Vector3 positionOffset, Vector3 rotationOffset, float scale)
        {
            GameObject instance = Object.Instantiate(prefab, _character.CharacterContainer.AnimatorController.CustomBackpackTransform);
            _backPackContainer = instance.GetComponent<ParticleBackpackContainer>();
            _backPackContainer.Transform.localPosition += positionOffset;
            _backPackContainer.Transform.localRotation = Quaternion.Euler(rotationOffset);
            _backPackContainer.Transform.localScale = Vector3.one * scale;
            _particles = _backPackContainer.ParticleSystem;
            _particles.Play();
        }

        // PORTED_RVA: 0x5e56c14
        protected override void OnDispose()
        {
            _backPackContainer.ParticleSystem.Stop();
            Object.Destroy(_backPackContainer.gameObject);
        }
    }
}
