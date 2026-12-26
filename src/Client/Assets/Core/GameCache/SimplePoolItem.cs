// PORTED_CLASS: Assets.Core.GameCache.SimplePoolItem
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.GameCache
{
    public class SimplePoolItem : PoolItemController
    {
        private IObjectsCacheManager _cacheManager;

        // PORTED_RVA: 0x5b56548
        public void Init(IObjectsCacheManager cacheManager)
        {
            _cacheManager = cacheManager;
            gameObject.SetSafeActive(true);
            InnerInit(cacheManager);
        }

        // PORTED_RVA: 0x5b5659c
        public void SetParent(Transform parent)
        {
            transform.SetParent(parent, false);
        }

        // PORTED_RVA: 0x5b565c8
        public void SetPosition(Vector3 position)
        {
            transform.localPosition = position;
        }

        // PORTED_RVA: 0x5b56610
        public void Release()
        {
            gameObject.SetSafeActive(false);
            _cacheManager.Release(this);
        }

        // PORTED_RVA: 0x5b566d0
        public SimplePoolItem()
        {
        }
    }
}
