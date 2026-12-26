// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.DynamicLoadingObjectsController
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.DynamicObjectsLoaders;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Description;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Models.Users.LocationObject
{
    public class DynamicLoadingObjectsController
    {
        private readonly Descriptions<LoadedObjects> _allLoadedObjects = new Descriptions<LoadedObjects>();
        private readonly LocationModel _locationModel;
        private readonly ReflectionController _reflectionController;
        private uint _loadRequests;

        // PORTED_RVA: 0x60718c4
        public bool IsWaitingForLoad => _loadRequests != 0;

        // PORTED_RVA: 0x60718d4
        public DynamicLoadingObjectsController(LocationModel locationModel, ReflectionController reflectionController = null)
        {
            _locationModel = locationModel;
            _reflectionController = reflectionController;
        }

        // PORTED_RVA: 0x607198c
        public void Init()
        {
            _locationModel.DynamicLoadingObjectsModel.NeedLoad += OnAsyncLoad;
            _locationModel.DynamicLoadingObjectsModel.NeedRemove += OnAsyncRemove;
        }

        // PORTED_RVA: 0x6071bd8
        private async void OnAsyncLoad(string type, string addressablesLink, int objectsPerFrame, IDictionary<string, object> param, BoolFlag isLoadFinish)
        {
            _loadRequests++;
            IDynamicObjectsLoader loader = FactoryManager.Factory.Build<IDynamicObjectsLoader>(type, addressablesLink, objectsPerFrame, param);
            LoadedObjects loadedObjects = await loader.Load();
            if (loadedObjects != null && loadedObjects.Objects != null)
            {
                foreach (GameObject obj in loadedObjects.Objects)
                {
                    if (_reflectionController != null)
                    {
                        _reflectionController.RegisterReflectionObjects(obj);
                    }
                }
            }

            await PrewarmLoadedObjects(loadedObjects);
            _allLoadedObjects.Add(addressablesLink, loadedObjects);
            isLoadFinish.SetActive(true);
            _loadRequests--;
        }

        // PORTED_RVA: 0x6071cf4
        private async void OnAsyncRemove(string key, int numObjectsPerFrame, BoolFlag isRemoveFinish)
        {
            if (!_allLoadedObjects.TryGetValue(key, out LoadedObjects loadedObjects))
            {
                return;
            }

            _allLoadedObjects.Remove(key);
            int counter = 0;
            foreach (GameObject obj in loadedObjects.Objects)
            {
                if (counter >= numObjectsPerFrame)
                {
                    counter = 0;
                    await Task.Yield();
                }

                if (_reflectionController != null)
                {
                    _reflectionController.UnregisterReflectionObjects(obj);
                }

                Object.Destroy(obj);
                counter++;
            }

            foreach (AsyncOperationHandle handle in loadedObjects.Handles)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }

            isRemoveFinish.SetActive(true);
        }

        // PORTED_RVA: 0x6071de0
        public void Dispose()
        {
            _locationModel.DynamicLoadingObjectsModel.NeedLoad -= OnAsyncLoad;
            _locationModel.DynamicLoadingObjectsModel.NeedRemove -= OnAsyncRemove;

            foreach (LoadedObjects loadedObjects in _allLoadedObjects.Values)
            {
                foreach (GameObject obj in loadedObjects.Objects)
                {
                    if (_reflectionController != null)
                    {
                        _reflectionController.UnregisterReflectionObjects(obj);
                    }

                    Object.Destroy(obj);
                }

                foreach (AsyncOperationHandle handle in loadedObjects.Handles)
                {
                    if (handle.IsValid())
                    {
                        Addressables.Release(handle);
                    }
                }
            }

            _allLoadedObjects.Clear();
            _locationModel.DynamicLoadingObjectsModel.Dispose();
        }

        // PORTED_RVA: 0x6072680
        private static async IAwaiter<Unit> PrewarmLoadedObjects(LoadedObjects loadedObjects)
        {
            if (loadedObjects == null || loadedObjects.Objects == null || loadedObjects.Objects.Count == 0)
            {
                return Unit.unit;
            }

            CameraPrewarmShaders prewarm = CameraPrewarmShaders.Current;
            if (prewarm == null)
            {
                prewarm = Object.FindObjectOfType<CameraPrewarmShaders>();
            }

            if (prewarm == null)
            {
                return Unit.unit;
            }

            await prewarm.StartPrewarmByGameObjectsAsync(loadedObjects.Objects);
            return Unit.unit;
        }
    }
}
