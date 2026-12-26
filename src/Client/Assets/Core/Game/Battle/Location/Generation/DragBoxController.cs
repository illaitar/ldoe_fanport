// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.DragBoxController
using System;
using System.Threading;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public sealed class DragBoxController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
    {
        public global::Assets.Core.Game.Battle.Location.Generation.DragBoxContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel _dragBoxModel;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Game.Battle.Equipment.DragBoxInfectionController _infection;
        private bool _fromGeneration;
        private bool _initBrokenState;
        private global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView _dragBoxView;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private bool _isDisposed;
        private bool _hasPlacement;
        private global::UnityEngine.Vector3 _placedPosition;
        private global::UnityEngine.Quaternion _placedRotation;
        private global::UnityEngine.Vector3 _placedScale;

        // PORTED_RVA: 0x4aca6c8
        // PORTED_RVA: 0x4aca778
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4aca828
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _dragBoxModel;

        // PORTED_RVA: 0x4aca830
        // PORTED_RVA: 0x4aca838
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4aca840
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4aca858
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4aca870
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4aca894
        public string ControllerTag => "drag_box";

        // PORTED_RVA: 0x4aca8d4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel dragBoxModel, bool fromGeneration, bool isCreated)
        {
            _manager = manager;
            _isDisposed = false;
            _fromGeneration = fromGeneration;
            _dragBoxModel = dragBoxModel;
            _usePoint = new ActualProperty<Vector3>(Container.UsePoint);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            _dragBoxModel.SetProperty("use_point", _usePoint);
            _dragBoxModel.Changed += OnDragBoxModelChanged;
            _dragBoxView = _manager.References.DragBoxObjectViews[_dragBoxModel.Id];
            UpdateBroken();
            _initBrokenState = _dragBoxModel.Broken;
            if (_dragBoxView.IsInfection)
            {
                _infection = _manager.CacheManager.Take<DragBoxInfectionController>(CacheType.Object, "drag_box_infection");
                _infection.Init(_manager);
                _infection.Show(fromGeneration, dragBoxModel.CooldownStarted);
            }
            Container.Collider.enabled = true;
            if (!isCreated)
            {
                Container.BoxAnimator.SetTrigger("Drop");
                if (Container.SfxInstanceController != null)
                {
                    Container.SfxInstanceController.Play();
                }
            }
            dragBoxModel.SetBounds(Container.Collider.bounds);
            _locationObjectController = new LocationObjectController(dragBoxModel, battleController.BattleContext);
            _locationObjectController.Init();
            foreach (DragBoxExtensionComponent extensionComponent in Container.ExtensionComponents)
            {
                extensionComponent.Init(manager, _dragBoxView);
            }
            IsInitialized = true;
            DisposeIfNeeded();
        }

        // PORTED_RVA: 0x4acb02c
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.parent.TransformPoint(Container.UseTransform.localPosition + CachedTransform.rotation * Container.UsePoint);
        }

        // PORTED_RVA: 0x4acb0e0
        public void HideInfection()
        {
            if (_infection != null)
            {
                _infection.Hide(false);
            }
        }

        // PORTED_RVA: 0x4acb16c
        private void OnDragBoxModelChanged(global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel lootObject)
        {
            if (_initBrokenState != _dragBoxModel.Broken && Container.Sfx != null)
            {
                Container.Sfx.Play();
            }
            UpdateBroken();
            DisposeIfNeeded();
        }

        // PORTED_RVA: 0x4acaf88
        // PORTED_RVA: 0x4acbce0
        private async void DisposeIfNeeded()
        {
            if (!_dragBoxModel.Broken || _dragBoxModel.HasBrokenReward())
            {
                return;
            }
            CancellationToken cancellationToken = destroyCancellationToken;
            if (Container.Sfx != null)
            {
                Container.Collider.enabled = false;
                await AsyncExtensions.WaitForDelay(TimeSpan.FromSeconds(Container.Sfx.main.duration)).WithCancellationToken(cancellationToken);
            }
            if (!cancellationToken.IsCancellationRequested)
            {
                Reset();
            }
        }

        // PORTED_RVA: 0x4acae68
        private void UpdateBroken()
        {
            if (_dragBoxModel.Taken)
            {
                return;
            }
            if (Container.NormalGo != null)
            {
                Container.NormalGo.SetSafeActive(!_dragBoxModel.Broken);
            }
            if (Container.BrokenGo != null)
            {
                Container.BrokenGo.SetSafeActive(_dragBoxModel.Broken);
            }
        }

        // PORTED_RVA: 0x4acb224
        public void SetPosition(global::UnityEngine.Vector3 instancePosition, global::UnityEngine.Quaternion instanceRotation, global::UnityEngine.Vector3 instanceScale)
        {
            _hasPlacement = true;
            _placedPosition = instancePosition;
            _placedRotation = instanceRotation;
            _placedScale = instanceScale;
            if (Physics.Raycast(new Ray(instancePosition + Vector3.up * 2f, Vector3.down), out RaycastHit hitInfo, 10f, 1 << LayerMask.NameToLayer("Ground")))
            {
                instancePosition = hitInfo.point;
                instanceRotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal) * instanceRotation;
            }
            Container.Transform.position = instancePosition;
            Container.Transform.rotation = instanceRotation;
            Container.Transform.localScale = instanceScale;
            _dragBoxModel.SetBounds(Container.Collider.bounds);
            if (_infection != null)
            {
                _infection.Container.Transform.position = instancePosition;
                _infection.Container.Transform.rotation = instanceRotation;
                if (_fromGeneration)
                {
                    Container.Transform.position = _infection.Container.InitBoxPlacer.position;
                }
            }
        }

        // PORTED_RVA: 0x4acb6d4
        public void Reground()
        {
            if (_hasPlacement && IsInitialized && !_isDisposed && _dragBoxModel != null && !_dragBoxModel.Taken)
            {
                SetPosition(_placedPosition, _placedRotation, _placedScale);
            }
        }

        // PORTED_RVA: 0x4acb744
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _dragBoxModel != null && !_dragBoxModel.Taken && Container.Collider.enabled;
        }

        // PORTED_RVA: 0x4acb78c
        public override void Dispose()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
                Reset();
                _usePoint = null;
                _dragBoxView = null;
                _dragBoxModel = null;
                _manager = null;
                Container = null;
            }
        }

        // PORTED_RVA: 0x4acb800
        private void Reset()
        {
            IsInitialized = false;
            _hasPlacement = false;
            StopAllCoroutines();
            if (_usePoint != null)
            {
                if (Container != null && Container.UseTransform != null && Container.UseTransform.parent != null)
                {
                    _usePoint.Value = OnUpdateUsePoint();
                }
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }
            _locationObjectController?.Dispose();
            _locationObjectController = null;
            if (Container != null && Container.Sfx != null)
            {
                Container.Sfx.Stop();
            }
            _infection?.Dispose();
            _infection = null;
            if (_dragBoxModel != null)
            {
                _dragBoxModel.Changed -= OnDragBoxModelChanged;
            }
            if (Container != null && Container.ExtensionComponents != null)
            {
                foreach (DragBoxExtensionComponent extensionComponent in Container.ExtensionComponents)
                {
                    extensionComponent?.Dispose();
                }
            }
            GameObject gameObject = Container != null ? (Container.GameObject != null ? Container.GameObject : Container.gameObject) : null;
            if (gameObject != null)
            {
                global::UnityEngine.Object.Destroy(gameObject);
            }
            Action<ITargetController> onDestroyObject = OnDestroyObject;
            OnDestroyObject = null;
            onDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4acbcd8
        public DragBoxController()
        {
        }
    }
}
