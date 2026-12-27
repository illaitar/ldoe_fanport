// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcSettingsModuleBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public abstract class PcSettingsModuleBase
    {
        protected GameManager _manager;

        // PORTED_RVA: 0x4f004e0
        // PORTED_RVA: 0x4f009bc
        public event Action Changed;

        // PORTED_RVA: 0x4efe440
        protected PcSettingsModuleBase(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4f00684
        public void Init()
        {
            OnInit();
        }

        // PORTED_RVA: 0x4f009b0
        public void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x4f0087c
        public void ResetToDefaults()
        {
            OnResetToDefaults();
        }

        // PORTED_RVA: 0x4efe730
        protected void CallChanged()
        {
            Changed?.Invoke();
        }

        protected abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnResetToDefaults();
    }
}
