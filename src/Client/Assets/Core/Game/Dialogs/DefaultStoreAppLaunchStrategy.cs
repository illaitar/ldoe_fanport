// PORTED_CLASS: Assets.Core.Game.Dialogs.DefaultStoreAppLaunchStrategy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public sealed class DefaultStoreAppLaunchStrategy : IStoreAppLaunchStrategy
    {
        // PORTED_RVA: 0x4d39384
        public IAwaiter<Unit> LaunchAppUpdateAsync(string appUrl)
        {
            Application.OpenURL(appUrl);
            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x4d3944c
        public IAwaiter<Unit> OpenAppInStoreAsync(string appUrl)
        {
            Application.OpenURL(appUrl);
            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x4d38024
        public DefaultStoreAppLaunchStrategy()
        {
        }
    }
}
