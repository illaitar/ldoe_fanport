// PORTED_CLASS: Assets.Core.GameCache.ObjectPoolController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Core.Sync.ViewDescriptions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.GameCache
{
    [Serializable]
    public class ObjectPoolController
    {
        public string Key;
        public int Count;
        public LoaderType LoaderType = LoaderType.Pool;
        private GameObject _template;
        public string Addressable;
        [Space]
        public bool IsLocalPool;
        public Vector3 Offset;
        public Transform ParentTransform;
        [Space]
        public HashSet<PoolItemController> Objects = new HashSet<PoolItemController>();
        private readonly Queue<IPoolItemObject> _queue = new Queue<IPoolItemObject>();

        // PORTED_RVA: 0x5b52a58
        public GameObject GetTemplate(LoadManager loadManager)
        {
            if (_template == null)
            {
                _template = loadManager.GetLoader(LoaderType).Get<GameObject>(Addressable);
            }
            return _template;
        }

        // PORTED_RVA: 0x5b52b20
        public async IAwaiter<GameObject> GetTemplateAsync(LoadManager loadManager)
        {
            if (_template == null)
            {
                _template = await loadManager.GetLoader(LoaderType).GetAsync<GameObject>(Addressable);
            }
            return _template;
        }

        // PORTED_RVA: 0x5b52c08
        public void Init(Transform parent)
        {
            if (ParentTransform == null)
            {
                ParentTransform = parent;
            }
            foreach (PoolItemController @object in Objects)
            {
                if (@object != null)
                {
                    @object.Key = Key;
                    Add(@object);
                }
            }
        }

        // PORTED_RVA: 0x5b52ea8
        public void InitDynamic(SyncPoolItemViewDescription viewDescription, int count, Transform parent)
        {
            Key = viewDescription.Id;
            Count = count;
            IsLocalPool = viewDescription.IsLocalPool;
            Offset = viewDescription.Offset;
            Addressable = viewDescription.Addressables;
            Init(parent);
        }

        // PORTED_RVA: 0x5b52f1c
        private PoolItemController CreateItemPoolController(LoadManager loadManager)
        {
            PoolItemController component = global::UnityEngine.Object.Instantiate(GetTemplate(loadManager), ParentTransform, false).GetComponent<PoolItemController>();
            component.Key = Key;
            Objects.Add(component);
            return component;
        }

        // PORTED_RVA: 0x5b5301c
        private async IAwaiter<PoolItemController> CreateItemPoolControllerAsync(LoadManager loadManager)
        {
            PoolItemController component = global::UnityEngine.Object.Instantiate(await GetTemplateAsync(loadManager), ParentTransform, false).GetComponent<PoolItemController>();
            component.Key = Key;
            Objects.Add(component);
            return component;
        }

        // PORTED_RVA: 0x5b52dd8
        public void Add(IPoolItemObject obj)
        {
            obj.State = true;
            _queue.Enqueue(obj);
        }

        // PORTED_RVA: 0x5b53104
        public void Release(PoolItemController obj)
        {
            obj.Prepare();
            if (IsLocalPool)
            {
                obj.CachedTransform.localPosition = Offset;
            }
            else
            {
                obj.CachedTransform.SetParent(ParentTransform, false);
            }
            _queue.Enqueue(obj);
        }

        // PORTED_RVA: 0x5b531b4
        public IPoolItemObject Take(LoadManager loadManager)
        {
            IPoolItemObject poolItemObject;
            if (_queue.Count == 0)
            {
                if (GetTemplate(loadManager) == null)
                {
                    return null;
                }
                poolItemObject = CreateItemPoolController(loadManager);
            }
            else
            {
                poolItemObject = _queue.Dequeue();
            }
            poolItemObject.State = false;
            return poolItemObject;
        }

        // PORTED_RVA: 0x5b53300
        public async IAwaiter<IPoolItemObject> TakeAsync(LoadManager loadManager)
        {
            IPoolItemObject poolItemObject;
            if (_queue.Count == 0)
            {
                if (await GetTemplateAsync(loadManager) == null)
                {
                    return null;
                }
                poolItemObject = await CreateItemPoolControllerAsync(loadManager);
            }
            else
            {
                poolItemObject = _queue.Dequeue();
            }
            poolItemObject.State = false;
            return poolItemObject;
        }

        // PORTED_RVA: 0x5b533e8
        public bool HasFreeItems()
        {
            return _queue.Count != 0;
        }

        // PORTED_RVA: 0x5b53438
        public void Dispose()
        {
            while (HasFreeItems())
            {
                _queue.Dequeue().Disable();
            }
            if (_template != null && !string.IsNullOrEmpty(Addressable) && GameManager.Instance != null)
            {
                GameManager.Instance.LoadManager.GetLoader(LoaderType).ReleaseAsset(Addressable);
                _template = null;
            }
            _queue.Clear();
            Objects.Clear();
        }

        // PORTED_RVA: 0x5b53668
        public void Remove(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_queue.Count == 0)
                {
                    break;
                }
                PoolItemController poolItemController = (PoolItemController)_queue.Dequeue();
                Objects.Remove(poolItemController);
                poolItemController.Dispose();
            }
        }

        // PORTED_RVA: 0x5b53780
        public void Remove(PoolItemController item)
        {
            if (!_queue.Contains(item))
            {
                return;
            }
            Objects.Remove(item);
            IEnumerable<IPoolItemObject> enumerable = _queue.Where((IPoolItemObject queuedItem) => queuedItem != (IPoolItemObject)item);
            _queue.Clear();
            foreach (IPoolItemObject item2 in enumerable)
            {
                _queue.Enqueue(item2);
            }
        }

        // PORTED_RVA: 0x5b53b78
        public ObjectPoolController()
        {
        }
    }
}
