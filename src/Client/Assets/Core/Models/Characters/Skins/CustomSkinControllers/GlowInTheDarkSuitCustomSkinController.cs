// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.GlowInTheDarkSuitCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class GlowInTheDarkSuitCustomSkinController : CustomSkinController
    {
        private const float _sunPowerThreshold = 0.01f;
        private MaterialPropertyBlock _propertyBlock;
        private float _currentSunPower;

        // PORTED_RVA: 0x5e58964
        public GlowInTheDarkSuitCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e586ac
        protected override void OnInit()
        {
            _propertyBlock = new MaterialPropertyBlock();
            UpdateRenderers(_battleController.LocationController.GetClampedSunPower());
        }

        // PORTED_RVA: 0x5e58910
        public override void Update(double deltaTime)
        {
            float clampedSunPower = _battleController.LocationController.GetClampedSunPower();
            if (Math.Abs(clampedSunPower - _currentSunPower) >= _sunPowerThreshold)
            {
                UpdateRenderers(clampedSunPower);
            }
        }

        // PORTED_RVA: 0x5e58734
        private void UpdateRenderers(float sunPower)
        {
            _currentSunPower = sunPower;
            _propertyBlock.SetFloat(Consts.PropertyEmitValue, 1f - _currentSunPower);
            foreach (Renderer renderer in _character.CharacterContainer.Renderers)
            {
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }

        // PORTED_RVA: 0x5e58960
        protected override void OnDispose()
        {
        }
    }
}
