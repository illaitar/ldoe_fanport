// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Gallery.IosNativeCallbacks
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.PlatformDependencySystems.Gallery
{
    public class IosNativeCallbacks : MonoManagerBase
    {
        // PORTED_RVA: 0x482a5a8
        // PORTED_RVA: 0x482aaa8
        public event Action OnShowPermission;

        // PORTED_RVA: 0x482a644
        // PORTED_RVA: 0x482ab44
        public event Action OnOpenSettings;

        // PORTED_RVA: 0x482abe0
        // PORTED_RVA: 0x482ac7c
        public event Action OnErrorIdfa;

        // PORTED_RVA: 0x482ad18
        // PORTED_RVA: 0x482adb4
        public event Action OnAuthorizedIdfa;

        // PORTED_RVA: 0x482ae50
        public void ShowPermission()
        {
            OnShowPermission?.Invoke();
        }

        // PORTED_RVA: 0x482ae6c
        public void OpenSettings()
        {
            OnOpenSettings?.Invoke();
        }

        // PORTED_RVA: 0x482ae88
        public void ErrorShowIdfa()
        {
            OnErrorIdfa?.Invoke();
        }

        // PORTED_RVA: 0x482aea4
        public void IdfaAuthorized()
        {
            OnAuthorizedIdfa?.Invoke();
        }

        // PORTED_RVA: 0x482aec0
        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x482af54
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x482af58
        public IosNativeCallbacks()
        {
        }
    }
}
