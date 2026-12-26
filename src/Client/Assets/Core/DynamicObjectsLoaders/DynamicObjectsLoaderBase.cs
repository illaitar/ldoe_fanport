// PORTED_CLASS: Assets.Core.DynamicObjectsLoaders.DynamicObjectsLoaderBase
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Users.LocationObject;
using Framework.Legacy.Core.Awaiter;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.DynamicObjectsLoaders
{
    public abstract class DynamicObjectsLoaderBase : IDynamicObjectsLoader
    {
        protected readonly IDictionary<string, object> _param;

        // PORTED_RVA: 0x5b6907c
        protected DynamicObjectsLoaderBase(IDictionary<string, object> param)
        {
            _param = param;
        }

        public abstract IAwaiter<LoadedObjects> Load();

        // PORTED_RVA: 0x661c004
        protected async IAwaiter<AsyncOperationHandle<TAsset>> LoadAssets<TAsset>(string addressablesLink)
        {
            AsyncOperationHandle<TAsset> handle = Addressables.LoadAssetAsync<TAsset>(addressablesLink);
            await handle.Task.ContinueInMainThread();
            return handle;
        }
    }
}
