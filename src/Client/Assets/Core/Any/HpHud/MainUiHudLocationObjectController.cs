// PORTED_CLASS: Assets.Core.Any.HpHud.MainUiHudLocationObjectController
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class MainUiHudLocationObjectController : PoolItemController
    {
        [SerializeField]
        private UiHpHudLocationObjectController _uiHpHudController;

        [SerializeField]
        private FollowUi _followUi;

        // PORTED_RVA: 0x53444e4
        public void Init(IViewContext viewContext, Transform followTransform, float hpBarOffset, int currentHp, int maxHp)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            InnerInit(viewContext.CacheManager);
            _uiHpHudController.Init(currentHp, maxHp);
            _followUi.Init(viewContext.UiController.MainCanvas, viewContext.UiController.MainCamera);
            _followUi.Follow(new FollowTransformTarget(followTransform, true), hpBarOffset);
        }

        // PORTED_RVA: 0x5344854
        public void UpdateHp(int currentHp, int maxHp)
        {
            _uiHpHudController.UpdateHp(currentHp, maxHp);
        }

        // PORTED_RVA: 0x5344884
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _uiHpHudController.Dispose();
            _followUi.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x53448e0
        public MainUiHudLocationObjectController()
        {
        }
    }
}
