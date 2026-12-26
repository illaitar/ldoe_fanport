// PORTED_CLASS: Assets.Core.Game.Battle.UiLightController
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class UiLightController : ControllerBase
    {
        public Light Light;
        private int _usersCount;

        // PORTED_RVA: 0x4a49f94
        public void Init()
        {
            UpdateLight();
        }

        // PORTED_RVA: 0x4a49fc0
        public void Take()
        {
            _usersCount++;
            UpdateLight();
        }

        // PORTED_RVA: 0x4a49fd0
        public void Release()
        {
            _usersCount = Math.Max(0, _usersCount - 1);
            UpdateLight();
        }

        // PORTED_RVA: 0x4a49fe4
        public void SetBright()
        {
            Light.intensity = 1.1f;
        }

        // PORTED_RVA: 0x4a4a004
        public void SetDark()
        {
            Light.intensity = 0.3f;
        }

        // PORTED_RVA: 0x4a4a024
        public void SetCustomIntensity(float intensity)
        {
            Light.intensity = intensity;
        }

        // PORTED_RVA: 0x4a49f98
        private void UpdateLight()
        {
            Light.enabled = _usersCount != 0;
        }

        // PORTED_RVA: 0x4a4a03c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4a4a040
        public UiLightController()
        {
        }
    }
}
