// PORTED_CLASS: Assets.Core.GameCache.PoolItemController
using Assets.Core.Game;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.GameCache
{
    public abstract class PoolItemController : ControllerBase, IPoolItemObject
    {
        private IObjectsCacheManager _cacheManager;
        private bool _destroyAfterDispose;

        // PORTED_RVA: 0x5b562d4
        public string Key { get; set; }

        // PORTED_RVA: 0x5b562e4
        public bool State { get; set; }

        // PORTED_RVA: 0x5b562f4
        public bool IsInited { get; set; }

        // PORTED_RVA: 0x5b56304
        public bool DestroyOnRelease { get; set; }

        // PORTED_RVA: 0x5b56314
        public CacheType Type { get; set; }

        // PORTED_RVA: 0x5b56324
        public void DestroyAfterDispose()
        {
            _destroyAfterDispose = true;
        }

        // PORTED_RVA: 0x5b5217c
        protected void InnerInit(IObjectsCacheManager cacheManager)
        {
            _cacheManager = cacheManager;
            IsInited = true;
        }

        // PORTED_RVA: 0x5b56330
        public virtual void Prepare()
        {
            State = false;
        }

        // PORTED_RVA: 0x5b56338
        public void Disable()
        {
            if (gameObject != null)
            {
                gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5b523f0
        public override void Dispose()
        {
            if (IsInited)
            {
                IsInited = false;
                if (_destroyAfterDispose)
                {
                    global::UnityEngine.Object.Destroy(gameObject);
                }
                else
                {
                    _cacheManager.Release(this);
                }
            }
        }

        // PORTED_RVA: 0x5b563d8
        public void OnDestroy()
        {
            if (!_destroyAfterDispose && _cacheManager != null)
            {
                _cacheManager.RemoveDestroyedItem(this);
            }
            OnDestroying();
        }

        // PORTED_RVA: 0x5b56498
        protected virtual void OnDestroying()
        {
        }

        // PORTED_RVA: 0x5b521a8
        protected PoolItemController()
        {
        }
    }
}
