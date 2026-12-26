// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NpcFakeThrowItemFlightLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class NpcFakeThrowItemFlightLocationActionView : LocationActionView<NpcFakeThrowItemFlightLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly NpcMultipleThrowItemsLocationActionViewDescription _parentViewDescription;
        private ThrowableItemController _itemController;
        private LocationObjectController _locationObjectController;
        private IAreaTelegraph _telegraph;

        // PORTED_RVA: 0x4635d44
        public NpcFakeThrowItemFlightLocationActionView(GameManager manager, BattleController battleController, NpcFakeThrowItemFlightLocationAction action)
            : base(manager, battleController, action)
        {
            _parentViewDescription = manager.References.LocationActionsView.Get<NpcMultipleThrowItemsLocationActionViewDescription>(action.ParentDescription.Id);
        }

        // PORTED_RVA: 0x4635e10
        protected override void OnInit()
        {
            _itemController = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, Action.PoolItemId);
            _itemController.Init(Manager);
            _itemController.SetCollidersEnabled(false);
            _itemController.gameObject.SetSafeActive(false);
            if (!_parentViewDescription.HideTelegraphs)
            {
                ShowTelegraph();
            }
            Attach();
        }

        // PORTED_RVA: 0x4636104
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
            Action.ItemLaunched += OnItemLaunched;
            Action.ItemLanded += OnItemLanded;
        }

        // PORTED_RVA: 0x463624c
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
            Action.ItemLaunched -= OnItemLaunched;
            Action.ItemLanded -= OnItemLanded;
        }

        // PORTED_RVA: 0x4635ef0
        private void ShowTelegraph()
        {
            float prepareThrowTime = Action.ParentDescription.PrepareThrowTime;
            float flightTime = Action.CalcFlightTime(Action.GetStartPosition(), Action.TargetPosition);
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, _parentViewDescription.AreaPrefabId);
            _telegraph.Init(BattleController.BattleContext, Action.TargetPosition, Vector3.zero, prepareThrowTime + flightTime, Action.ParentDescription.Radius, 360f);
        }

        // PORTED_RVA: 0x4636394
        private void OnUpdate(double deltaTime)
        {
            if (Action.IsLaunched && _itemController != null)
            {
                _itemController.transform.SetPositionAndRotation(Action.CurrentPosition, CalcRotation());
            }
        }

        // PORTED_RVA: 0x4636650
        private void OnItemLaunched()
        {
            _itemController.gameObject.SetSafeActive(true);
            _itemController.SetParentPositionRotation(BattleController.LocationController.CachedTransform, Action.StartPosition, CalcRotation());
            _itemController.PlayFlightEffects();
            _itemController.PlayStartSfx();
            _locationObjectController = new ComponentsObjectController(_itemController.Container, Action.Item, BattleController.BattleContext);
            _locationObjectController.Init();
        }

        // PORTED_RVA: 0x46367c0
        private void OnItemLanded()
        {
            if (_parentViewDescription.TryGetRandomLandingSound(out string sound))
            {
                Manager.SoundManager.PlaySound(sound, Action.TargetPosition, true, 0f);
            }
            _itemController.PlayDestroySfx(BattleController.LocationController.DestroySfxPool);
            _itemController.DestroyProjectileAfterDelay(Manager.CacheManager);
            _itemController = null;
        }

        // PORTED_RVA: 0x4636498
        private Quaternion CalcRotation()
        {
            Vector3 direction = Action.CurrentVelocity;
            if (direction.sqrMagnitude <= 0.001f)
            {
                direction = Action.TargetPosition - Action.CurrentPosition;
            }
            return direction.sqrMagnitude <= 0.001f ? Quaternion.identity : Quaternion.LookRotation(direction.normalized);
        }

        // PORTED_RVA: 0x4636884
        protected override void OnActionComplete(ILocationAction action)
        {
            Release();
        }

        // PORTED_RVA: 0x4636888
        private void Release()
        {
            Detach();
            TryReleaseTelegraph();
            TryReleaseItemController();
        }

        // PORTED_RVA: 0x46368a8
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4636964
        private void TryReleaseItemController()
        {
            if (_itemController != null)
            {
                _itemController.gameObject.SetSafeActive(true);
                _itemController.SetCollidersEnabled(true);
                _itemController.Dispose();
                Manager.CacheManager.Release(_itemController);
                _itemController = null;
            }
        }

        // PORTED_RVA: 0x4636a4c
        protected override void OnDispose()
        {
            Release();
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
                _locationObjectController = null;
            }
            base.OnDispose();
        }
    }
}
