// PORTED_CLASS: Assets.Core.Game.Battle.Target.UseLocationObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class UseLocationObjectController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Target.IUseTargetSelectionStyleOwner
    {
        [global::UnityEngine.SpaceAttribute]
        public float UseRadius;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider UseCollider;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform UseTransform;
        public global::UnityEngine.Vector3 UsePoint;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer _container;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _battleContext;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectModel _locationObjectModel;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private global::Assets.Core.Manager.IViewContext _viewContext;
        private global::Assets.Core.Models.Users.LocationObject.View.LocationObjectViewDescription _locationObjectView;

        // PORTED_RVA: 0x4a76048
        // PORTED_RVA: 0x4a760f8
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a761a8
        // PORTED_RVA: 0x4a761b0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4a761b8
        public string ControllerTag
        {
            get => LocationObject.LocationObjectId;
        }

        // PORTED_RVA: 0x4a76258
        public global::Assets.Core.Models.Users.LocationObject.View.UseTargetSelectionStyle Style
        {
            get => _locationObjectView.UseStyle;
        }

        // PORTED_RVA: 0x4a76270
        // PORTED_RVA: 0x4a76278
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject { get; private set; }

        // PORTED_RVA: 0x4a76280
        public global::Assets.Core.Models.Users.LocationObject.LocationObjectModel LocationObjectModel
        {
            get => _locationObjectModel;
        }

        // PORTED_RVA: 0x4a76288
        public float Radius
        {
            get => UseRadius;
        }

        // PORTED_RVA: 0x4a76290
        public global::UnityEngine.Collider Collider
        {
            get => UseCollider;
        }

        // PORTED_RVA: 0x4a76298
        public global::UnityEngine.Transform Transform
        {
            get => UseTransform;
        }

        // PORTED_RVA: 0x4a762a0
        public void SetContainer(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container)
        {
            _container = container;
        }

        // PORTED_RVA: 0x4a762a8
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _battleContext = context;
            _viewContext = viewContext;
            LocationObject = locationObject;
            _locationObjectModel = locationObject;
            _locationObjectView = context.References.LocationObjectsViews[locationObject.Description.Id];
            SetUsePointPosition();
            SetMiniMapIconPosition();
            _usePoint = new global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>(UsePoint);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            _locationObjectModel.SetProperty("use_point", _usePoint);
            InitCustomMapIcon();
            IsInitialized = true;
            if (_locationObjectView.UseRadius != 0f)
            {
                UseRadius = _locationObjectView.UseRadius;
            }
        }

        // PORTED_RVA: 0x4a764e4
        private void SetUsePointPosition()
        {
            if (_locationObjectView.UsePointPosition == global::UnityEngine.Vector3.zero)
            {
                return;
            }

            if (UseCollider is global::UnityEngine.SphereCollider sphereCollider)
            {
                sphereCollider.center = sphereCollider.transform.InverseTransformPoint(_locationObjectView.UsePointPosition);
            }
            else if (UseCollider is global::UnityEngine.BoxCollider boxCollider)
            {
                boxCollider.center = boxCollider.transform.InverseTransformPoint(_locationObjectView.UsePointPosition);
            }

            UseTransform.position = _locationObjectView.UsePointPosition;
        }

        // PORTED_RVA: 0x4a766a4
        private void SetMiniMapIconPosition()
        {
            if (_container == null || _container.MiniMapIcon == null || _locationObjectView.MinimapIconPosition == global::UnityEngine.Vector3.zero)
            {
                return;
            }

            _container.MiniMapIcon.transform.position = _locationObjectView.MinimapIconPosition;
        }

        // PORTED_RVA: 0x4a767f8
        private void InitCustomMapIcon()
        {
            string customMinimapIcon = _locationObjectView.CustomMinimapIcon;
            if (string.IsNullOrEmpty(customMinimapIcon))
            {
                return;
            }

            global::UnityEngine.GameObject prefab =
                _viewContext.EntityContext.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.GameObject>(customMinimapIcon);
            _container.MiniMapIconCustom = global::UnityEngine.Object.Instantiate(prefab, UseTransform);
            if (_container.MiniMapIcon != null)
            {
                global::Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController customIcon =
                    _container.MiniMapIconCustom.AddComponent<global::Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController>();
                global::Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController baseIcon =
                    _container.MiniMapIcon.GetComponent<global::Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController>();
                customIcon.Copy(baseIcon);
                if (_locationObjectView.MinimapIconScale != 0f)
                {
                    customIcon.Scale = _locationObjectView.MinimapIconScale;
                }
                customIcon.GameObject = _container.MiniMapIconCustom;
                customIcon.Init();
                _container.MiniMapIcon.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4a76ac8
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return UseTransform.parent.TransformPoint(UseTransform.localPosition + CachedTransform.rotation * UsePoint);
        }

        // PORTED_RVA: 0x4a76b68
        public void RestoreUsePoint()
        {
            _locationObjectModel.SetProperty("use_point", _usePoint);
            global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds> boundsProperty =
                _locationObjectModel.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds>>("bounds");
            boundsProperty.Value = UseCollider.bounds;
        }

        // PORTED_RVA: 0x4a76cd4
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _locationObjectModel.CheckToSelect(_battleContext, _battleContext.Player.Character);
        }

        // PORTED_RVA: 0x4a76d04
        public override void Dispose()
        {
            IsInitialized = false;
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }
            _usePoint = null;
            LocationObject = null;
            _locationObjectModel = null;
            if (OnDestroyObject != null)
            {
                OnDestroyObject(this);
            }
        }

        // PORTED_RVA: 0x4a76e0c
        public UseLocationObjectController()
        {
        }
    }
}
