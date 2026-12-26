// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingUiHudController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public abstract class BuildingUiHudController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        protected global::Assets.Core.Manager.GameManager _manager;
        protected global::Assets.Core.Models.Builder.Building.IBuilding _currentBuilding;
        protected global::Assets.Core.Game.Battle.BattleController _battleController;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.FollowUi _followUi;
        [global::UnityEngine.SerializeField]
        private float _verticalOffset;

        // PORTED_RVA: 0x4c1eb20
        private void Start()
        {
            if (!InitedController)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, false);
            }
        }

        // PORTED_RVA: 0x4c1bbd4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _currentBuilding = building;
            _battleController = _manager.GameSceneManager.CurrentScene.SceneController as global::Assets.Core.Game.Battle.BattleController;
            OnInit();
            Attach();
        }

        protected abstract void OnInit();
        protected abstract void Attach();
        protected abstract void Detach();

        // PORTED_RVA: 0x4c1b418
        public void UpdateFollowUiTarget(global::UnityEngine.Transform target)
        {
            _followUi.Init(_battleController.BattleUiController.MainCanvas, _battleController.BattleUiController.MainCamera);
            _followUi.Follow(new global::Assets.Core.Any.FollowTransformTarget(target, true), _verticalOffset);
        }

        public abstract void UpdateView();

        // PORTED_RVA: 0x4c1d3b4
        public void SetActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, isActive);
        }

        // PORTED_RVA: 0x4c1eb48
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            Detach();
            _followUi.Dispose();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, false);
            CallDisposed();
            base.Dispose();
        }

        // PORTED_RVA: 0x4c1ebbc
        protected BuildingUiHudController()
        {
        }
    }
}
