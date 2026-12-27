// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionRewardController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Manager.ModelViews.TooltipModelView _tooltipModelView;
        private global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo _singleRewardInfo;
        private bool _isClaimed;
        private bool _isRegular;
        // PORTED_RVA: 0x5185510
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
        }

        // PORTED_RVA: 0x5186bb4
        public void Show(global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo singleRewardInfo, bool isClaimed, bool isRegular)
        {
            _singleRewardInfo = singleRewardInfo;
            _isClaimed = isClaimed;
            _isRegular = isRegular;
            _container.SetActive(true);
            _container.SetImage(_manager.LoadManager.GetSprite(_singleRewardInfo.SpriteId));
            _container.SetAmount((int)_singleRewardInfo.Amount);
            _container.SetState(_isClaimed ? (_isRegular ? 2 : 1) : 0);
            singleRewardInfo.GetElementalAttackViewDescription(_manager.References).Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x5186f9c
        public void UpdateState(bool isClaimed)
        {
            if (!InitedController || _isClaimed == isClaimed)
            {
                return;
            }

            _isClaimed = isClaimed;
            _container.SetState(_isClaimed ? (_isRegular ? 2 : 1) : 0);
        }

        // PORTED_RVA: 0x5188920
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_singleRewardInfo == null)
            {
                return;
            }

            _tooltipModelView.ShowTooltip(
                _singleRewardInfo.Name,
                _singleRewardInfo.Description,
                transform.position,
                ((global::UnityEngine.RectTransform)transform).rect.width * 0.8f * global::UnityEngine.Vector3.up);
        }

        // PORTED_RVA: 0x5188a80
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5186dcc
        public void Hide()
        {
            _singleRewardInfo = null;
            _container.SetActive(false);
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5188aac
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5188af4
        public ExpeditionRewardController() { }
    }
}
