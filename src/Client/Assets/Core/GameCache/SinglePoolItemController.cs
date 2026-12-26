// PORTED_CLASS: Assets.Core.GameCache.SinglePoolItemController
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.GameCache
{
    public class SinglePoolItemController : PoolItemController
    {
        protected GameManager Manager;
        private int _poolLayer = -1;

        // PORTED_RVA: 0x5b566d8
        protected void ManagerInit(GameManager gameManager)
        {
            Manager = gameManager;
            InnerInit(gameManager.CacheManager);
        }

        // PORTED_RVA: 0x5b5671c
        public void SetLayer(int layer)
        {
            if (_poolLayer < 0)
            {
                _poolLayer = gameObject.layer;
            }
            gameObject.ChangeLayers(layer);
        }

        // PORTED_RVA: 0x5b56774
        public override void Dispose()
        {
            if (_poolLayer >= 0)
            {
                gameObject.ChangeLayers(_poolLayer);
                _poolLayer = -1;
            }
            base.Dispose();
            Manager = null;
        }

        // PORTED_RVA: 0x5b567c0
        public SinglePoolItemController()
        {
        }
    }
}
