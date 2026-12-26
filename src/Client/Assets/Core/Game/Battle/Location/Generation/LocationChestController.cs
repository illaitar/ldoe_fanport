// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationChestController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationChestController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
    {
        public global::Assets.Core.Game.Battle.Location.Generation.LocationChestContainer Container;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _actualPosition;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;
        private global::Assets.Core.Game.Battle.Location.MiniMap.LootObjectMinimapController _lootObjectMinimapController;
        private global::Assets.Core.Models.LootObjects.Views.LootObjectView _lootObjectView;
        protected global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        protected global::Assets.Core.Manager.IViewContext _viewContext;

        // PORTED_RVA: 0x4ace990
        // PORTED_RVA: 0x4acea40
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4aceaf0
        // PORTED_RVA: 0x4aceaf8
        public global::Assets.Core.Models.LootObjects.LootObjectModel LootModel { get; private set; }

        // PORTED_RVA: 0x4aceb00
        // PORTED_RVA: 0x4aceb08
        public global::Assets.Core.Models.Entity.IEntity LootEntity { get; protected set; }

        // PORTED_RVA: 0x4aceb10
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4aceb34
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => LootModel;

        // PORTED_RVA: 0x4aceb3c
        // PORTED_RVA: 0x4aceb44
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4aceb4c
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4aceb64
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4aceb7c
        public global::UnityEngine.Transform TargetTransform => Container.TargetTransform;

        // PORTED_RVA: 0x4aceb94
        public virtual string ControllerTag => "loot";

        // PORTED_RVA: 0x4ac9660
        public virtual void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _context = context;
            _viewContext = viewContext;
            LootModel = (LootObjectModel)locationObject;
            _lootObjectView = _context.References.LootObjectViews[LootModel.Id];
            LootEntity = _context.LocationModel;
            _locationObjectController = new ComponentsObjectController(Container, LootModel, _context);
            _locationObjectController.Init();
            UpdateViewStateByLockCount(true);
            AttachActualProperties(LootModel);
            LootModel.InitRadius(Radius);
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Init(LootModel);
                physicalCollisionController.OnEnter += OnPhysicsEnter;
                physicalCollisionController.OnExit += OnPhysicsExit;
            }
            if (Container.MiniMapIconLive != null)
            {
                _lootObjectMinimapController = new LootObjectMinimapController(context.References, LootModel, Container.MiniMapIconLive.GetComponent<MinimapIconController>());
            }
            else if (Container.MiniMapIconLoot != null)
            {
                _lootObjectMinimapController = new LootObjectMinimapController(context.References, LootModel, Container.MiniMapIconLoot.GetComponent<MinimapIconController>());
            }
            IsInitialized = true;
            LootModel.UnlockModel.OnChanged += OnLockChange;
        }

        // PORTED_RVA: 0x4acee68
        public void InitMiniMapIcon()
        {
            if (Container.MiniMapIconLive != null)
            {
                MinimapIconController component = Container.MiniMapIconLive.GetComponent<MinimapIconController>();
                if (component != null)
                {
                    component.Init();
                }
            }
            if (Container.MiniMapIconLoot != null)
            {
                MinimapIconController component2 = Container.MiniMapIconLoot.GetComponent<MinimapIconController>();
                if (component2 != null)
                {
                    component2.Init();
                }
            }
            _lootObjectMinimapController?.Activate();
        }

        // PORTED_RVA: 0x4acefe0
        private bool OnPhysicsExit(global::Assets.Core.Models.Users.LocationObject.ILocationObject other)
        {
            return LootModel.CallExit(other);
        }

        // PORTED_RVA: 0x4acf08c
        private bool OnPhysicsEnter(global::Assets.Core.Models.Users.LocationObject.ILocationObject other)
        {
            return LootModel.CallEnter(other);
        }

        // PORTED_RVA: 0x4acebd4
        private void AttachActualProperties(global::Assets.Core.Models.Users.LocationObject.ILocationObject building)
        {
            _actualPosition = building.GetProperty<ActualProperty<Vector3>>("actual_position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _actualBounds = building.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
        }

        // PORTED_RVA: 0x4acf138
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4acf180
        private global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4acf1a4
        private void DetachActualProperties()
        {
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
        }

        // PORTED_RVA: 0x4acf2c4
        public void SetPosition(global::UnityEngine.Vector3 instancePosition, global::UnityEngine.Quaternion instanceRotation, global::UnityEngine.Vector3 instanceScale)
        {
            Container.Transform.position = instancePosition;
            Container.Transform.rotation = instanceRotation;
            Container.Transform.localScale = instanceScale;
            LootModel.InitUsePosition(Container.UseTransform.position);
        }

        // PORTED_RVA: 0x4acf39c
        private void OnLockChange(bool _)
        {
            UpdateViewStateByLockCount(false);
        }

        // PORTED_RVA: 0x4acf3b0
        public virtual void UpdateViewStateByLockCount(bool isInstant)
        {
            int lockedCount = LootModel.UnlockModel.LockedCount;
            int lockCountForOpenGo = _lootObjectView.OverridenLockCountForOpenGo >= 0 ? _lootObjectView.OverridenLockCountForOpenGo : Container.LockCountForOpenGo;
            if (lockedCount <= Container.LockCountForOpenLid && Container.ChestLidTransform != null)
            {
                Container.ChestLidTransform.localRotation = Quaternion.Euler(Container.ChestLidOpenRotation);
            }
            if (Container.ClosedGo != null)
            {
                Container.ClosedGo.SetActive(lockedCount > lockCountForOpenGo);
            }
            if (Container.OpenedGo != null)
            {
                Container.OpenedGo.SetActive(lockedCount <= lockCountForOpenGo);
            }
            if (!isInstant && lockedCount == Container.LockCountForOpenSfx && Container.OpenSfx != null)
            {
                Container.OpenSfx.Activate(false, Vector3.zero, Container.UseTransform.position);
            }
        }

        // PORTED_RVA: 0x4acf654
        public bool ResourceCheckerContainsPoint(global::UnityEngine.Vector3 point)
        {
            if (Container.ResourceChecker == null)
            {
                return false;
            }
            return Container.ResourceChecker.bounds.Contains(point);
        }

        // PORTED_RVA: 0x4acd898
        public virtual bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return LootModel != null && LootModel.CheckToSelect(_context, _context.Player.Character);
        }

        // PORTED_RVA: 0x4acdb10
        public override void Dispose()
        {
            DetachActualProperties();
            _locationObjectController?.Dispose();
            _lootObjectMinimapController?.Deactivate();
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Dispose();
                physicalCollisionController.OnEnter -= OnPhysicsEnter;
                physicalCollisionController.OnExit -= OnPhysicsExit;
            }
            IsInitialized = false;
            OnDestroyObject?.Invoke(this);
            LootModel.UnlockModel.OnChanged -= OnLockChange;
        }

        // PORTED_RVA: 0x4ac9be4
        public LocationChestController()
        {
        }
    }
}
