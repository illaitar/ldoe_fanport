// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationResourceController
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationResourceController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
    {
        private static readonly int DissolveProperty = global::UnityEngine.Shader.PropertyToID("_Dissolve");
        private static readonly int CullModeProperty = global::UnityEngine.Shader.PropertyToID("_CullMode");
        public global::System.Action<global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController> OnGathered;
        public global::Assets.Core.Game.Battle.Location.Generation.LocationResourceContainer Container;
        private bool _gathered;
        private bool _isDisolve;
        private bool _dissolved;
        private float _dissolveTimer;
        private float _dissolveElapsedTime;
        private global::UnityEngine.Renderer _dissolveRenderer;
        private global::UnityEngine.Rendering.ShadowCastingMode _dissolveRendererShadowCastingMode;
        private bool _isDissolveRendererShadowDisabled;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _externalLocationObjectController;
        private bool _ownsLocationObjectController;
        private bool _isDisposed;
        private bool _isDissolveOverride;
        private global::UnityEngine.Vector3 _normalizedFallDirection;
        private float _impulse;

        // PORTED_RVA: 0x4ad3070
        // PORTED_RVA: 0x4ad3120
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ad31d0
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => ResourceModel;

        // PORTED_RVA: 0x4ad31d8
        // PORTED_RVA: 0x4ad31e0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk Chunk { get; private set; }

        // PORTED_RVA: 0x4ad31e8
        // PORTED_RVA: 0x4ad31f0
        public global::Assets.Core.Models.ResourceObjects.ResourceObjectModel ResourceModel { get; private set; }

        // PORTED_RVA: 0x4ad31f8
        // PORTED_RVA: 0x4ad3200
        public global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectView ResourceView { get; private set; }

        // PORTED_RVA: 0x4ad3208
        // PORTED_RVA: 0x4ad3210
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ad3218
        public bool IsGathered => _gathered;

        // PORTED_RVA: 0x4ad3220
        public global::UnityEngine.Collider Collider => Container.ColliderDistance;

        // PORTED_RVA: 0x4ad3238
        public global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ad3250
        // PORTED_RVA: 0x4ad3258
        public string ControllerTag { get; private set; }

        // PORTED_RVA: 0x4ad42e4
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4ad3260
        public void SetExternalLocationObjectController(global::Assets.Core.Models.Users.LocationObject.LocationObjectController locationObjectController)
        {
            _externalLocationObjectController = locationObjectController;
        }

        // PORTED_RVA: 0x4ad3268
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, global::Assets.Core.Models.ResourceObjects.ResourceObjectModel resourceModel)
        {
            _manager = manager;
            _isDisposed = false;
            ResourceModel = resourceModel;
            ResourceModel.OnAmountChanged += OnAmountChanged;
            _battleController = battleController;
            _ownsLocationObjectController = _externalLocationObjectController == null;
            if (_externalLocationObjectController == null)
            {
                _locationObjectController = new LocationObjectController(ResourceModel, _battleController.BattleContext);
                _locationObjectController.Init();
            }
            else
            {
                _locationObjectController = _externalLocationObjectController;
                _externalLocationObjectController = null;
            }
            ResourceView = _manager.References.ResourceObjectViews[ResourceModel.Id];
            Chunk = chunk;
            if (Container.FractureRenderer != null && Container.FractureRenderer.sharedMaterial != null)
            {
                _dissolveRenderer = Container.FractureRenderer;
            }
            else if (Container.ResourceRenderer.sharedMaterial != null)
            {
                _dissolveRenderer = Container.ResourceRenderer;
            }
            if (_dissolveRenderer != null)
            {
                if (_materialPropertyBlock == null)
                {
                    _materialPropertyBlock = new MaterialPropertyBlock();
                }
                _dissolveRenderer.GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetFloat(DissolveProperty, 0f);
                _dissolveRenderer.SetPropertyBlock(_materialPropertyBlock);
                _dissolveRendererShadowCastingMode = _dissolveRenderer.shadowCastingMode;
            }
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Init(ResourceModel);
                physicalCollisionController.OnPreEnter += ResourceModel.CallPreEnter;
                physicalCollisionController.OnEnter += ResourceModel.CallEnter;
                physicalCollisionController.OnStay += ResourceModel.CallOnStay;
                physicalCollisionController.OnExit += ResourceModel.CallExit;
            }
            InitCustomMapIcon();
            if (Container.FractureObject != null)
            {
                Container.FractureObject.SetActive(false);
            }
            ResourceModel.OnBoundsUpdate += UpdateBounds;
            ControllerTag = "resource";
            UpdateBounds();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ad3cf0
        private void Cleanup()
        {
            if (ResourceModel != null)
            {
                if (Container != null && Container.PhysicalCollisionControllers != null)
                {
                    foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
                    {
                        physicalCollisionController.OnPreEnter -= ResourceModel.CallPreEnter;
                        physicalCollisionController.OnEnter -= ResourceModel.CallEnter;
                        physicalCollisionController.OnStay -= ResourceModel.CallOnStay;
                        physicalCollisionController.OnExit -= ResourceModel.CallExit;
                        physicalCollisionController.Dispose();
                    }
                }
                ResourceModel.OnBoundsUpdate -= UpdateBounds;
                ResourceModel.OnAmountChanged -= OnAmountChanged;
            }
            if (_ownsLocationObjectController && _locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }
            OnDestroyObject?.Invoke(this);
            OnDestroyObject = null;
            OnGathered = null;
            _gathered = false;
            _isDisolve = false;
            _dissolved = false;
            _isDissolveOverride = false;
            _dissolveTimer = 0f;
            _dissolveElapsedTime = 0f;
            _isDissolveRendererShadowDisabled = false;
            _dissolveRenderer = null;
            Chunk = null;
            ResourceModel = null;
            ResourceView = null;
            ControllerTag = null;
            _manager = null;
            _battleController = null;
            _locationObjectController = null;
            _externalLocationObjectController = null;
        }

        // PORTED_RVA: 0x4ad3acc
        private void InitCustomMapIcon()
        {
            string customMapIcon = ResourceView.CustomMapIcon;
            if (string.IsNullOrEmpty(customMapIcon))
            {
                return;
            }
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>(customMapIcon);
            Container.MiniMapIconCustom = Object.Instantiate(prefab, Container.Transform);
            if (Container.MiniMapIconLive != null)
            {
                MinimapIconController minimapIconController = Container.MiniMapIconCustom.AddComponent<MinimapIconController>();
                minimapIconController.Copy(Container.MiniMapIconLive.GetComponent<MinimapIconController>());
                minimapIconController.GameObject = Container.MiniMapIconCustom;
                Container.MiniMapIconLive.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ad3c90
        private void UpdateBounds()
        {
            ResourceModel.SetBounds(Container.ColliderDistance.bounds);
        }

        // PORTED_RVA: 0x4ad428c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return ResourceModel.CanUse(_battleController.BattleContext, model ?? _manager.Player.Character);
        }

        // PORTED_RVA: 0x4ad4308
        public void SetFallInfo(global::UnityEngine.Vector3 normalizedFallDirection, float impulse)
        {
            _normalizedFallDirection = normalizedFallDirection;
            _impulse = impulse;
            _isDissolveOverride = true;
        }

        // PORTED_RVA: 0x4ad431c
        private void OnAmountChanged(int old, int newAmount)
        {
            if (newAmount > 0 || _isDisolve)
            {
                return;
            }
            _isDisolve = true;
            if (!string.IsNullOrEmpty(ResourceView.DisolveSound))
            {
                _manager.SoundManager.PlaySound(ResourceView.DisolveSound, Container.Transform, true, false, SoundPriority.Important);
            }
            SetGathered(true);
            Container.Collider.enabled = false;
            if (Container.Obstacle != null)
            {
                Container.Obstacle.enabled = false;
            }
        }

        // PORTED_RVA: 0x4ad4450
        public void SetGathered(bool gathered, bool instant = false)
        {
            _gathered = gathered;
            if (gathered)
            {
                Container.ResourceRenderer.tag = "IgnoreMeshCombine";
                foreach (Renderer renderer in Container.AdditionalRenderers)
                {
                    renderer.tag = "IgnoreMeshCombine";
                }
                SetDissolved(!instant);
                CallOnGathered();
            }
            else
            {
                Container.ResourceRenderer.tag = "Untagged";
                foreach (Renderer renderer in Container.AdditionalRenderers)
                {
                    renderer.tag = "Untagged";
                }
                SetDissolved(false);
            }
        }

        // PORTED_RVA: 0x4ad4b70
        private void CallOnGathered()
        {
            OnGathered?.Invoke(this);
            if (Container.MiniMapIconLive != null)
            {
                Container.MiniMapIconLive.SetActive(false);
            }
            if (Container.MiniMapIconCustom != null)
            {
                Container.MiniMapIconCustom.SetActive(false);
            }
            if (Container.MiniMapIconLoot != null)
            {
                Container.MiniMapIconLoot.SetActive(true);
            }
            _battleController?.LocationController?.BlockedSlots?.RemoveSlots(this);
        }

        // PORTED_RVA: 0x4ad4700
        private void SetDissolved(bool dissolved)
        {
            _dissolved = dissolved;
            if (dissolved)
            {
                _dissolveElapsedTime = 0f;
                _dissolveRenderer.material.SetFloat(CullModeProperty, 0f);
                if (Container.FractureObject != null)
                {
                    Container.FractureObject.SetActive(true);
                    Container.ResourceRenderer.enabled = false;
                }
                else
                {
                    Container.ResourceRenderer.enabled = true;
                }
                if (Container.ResourceRigidbody != null)
                {
                    Container.ResourceRigidbody.isKinematic = false;
                    if (_isDissolveOverride)
                    {
                        Bounds bounds = Container.ColliderDistance.bounds;
                        Container.ResourceRigidbody.AddForceAtPosition(_normalizedFallDirection * _impulse, new Vector3(bounds.center.x, bounds.max.y * 0.9f, bounds.center.z), ForceMode.Impulse);
                    }
                    else
                    {
                        Vector3 torque = Quaternion.Euler(0f, Random.Range(Container.RigidbodyFallDirection.x, Container.RigidbodyFallDirection.y), 0f) * Vector3.forward;
                        Container.ResourceRigidbody.AddTorque(torque * 0.5f, ForceMode.Impulse);
                    }
                }
                RestoreDissolveRendererShadowCasting();
            }
            else
            {
                if (Container.FractureObject != null)
                {
                    Container.FractureObject.SetActive(false);
                }
                Container.ResourceRenderer.enabled = false;
                if (Container.ResourceRigidbody != null)
                {
                    Container.ResourceRigidbody.isKinematic = true;
                    Container.ResourceTransform.localPosition = Vector3.zero;
                    Container.ResourceTransform.localRotation = Quaternion.identity;
                }
                _dissolveTimer = 0f;
                _dissolveElapsedTime = 0f;
                SetDissolveValue(0f);
                RestoreDissolveRendererShadowCasting();
            }
        }

        // PORTED_RVA: 0x4ad4e5c
        public void Update()
        {
            if (_dissolved)
            {
                Dissolve();
            }
        }

        // PORTED_RVA: 0x4ad4e6c
        private void Dissolve()
        {
            _dissolveElapsedTime += Time.deltaTime;
            _dissolveTimer = Mathf.MoveTowards(_dissolveTimer, 1f, Container.DissolveSpeed * Time.deltaTime);
            DisableDissolveRendererShadowCastingIfNeeded();
            float dissolve = Mathf.Clamp01((1f - Mathf.Cos(_dissolveTimer * Mathf.PI * 0.5f)) * 2f - 1f);
            SetDissolveValue(dissolve);
            OnDissolved(dissolve);
            if (_dissolveTimer >= 1f)
            {
                SetDissolved(false);
            }
        }

        // PORTED_RVA: 0x4ad5028
        protected virtual void OnDissolved(float dissolve)
        {
        }

        // PORTED_RVA: 0x4ad4d64
        private void SetDissolveValue(float value)
        {
            if (_dissolveRenderer == null || _materialPropertyBlock == null)
            {
                return;
            }
            _dissolveRenderer.GetPropertyBlock(_materialPropertyBlock);
            _materialPropertyBlock.SetFloat(DissolveProperty, value);
            _dissolveRenderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x4ad4f78
        private void DisableDissolveRendererShadowCastingIfNeeded()
        {
            if (_isDissolveRendererShadowDisabled || _dissolveRenderer == null)
            {
                return;
            }
            float disableFallingShadowDelay = Container.DisableFallingShadowDelay;
            if (disableFallingShadowDelay >= 0f && _dissolveElapsedTime >= disableFallingShadowDelay)
            {
                _dissolveRenderer.shadowCastingMode = ShadowCastingMode.Off;
                _isDissolveRendererShadowDisabled = true;
            }
        }

        // PORTED_RVA: 0x4ad4ce0
        private void RestoreDissolveRendererShadowCasting()
        {
            if (_dissolveRenderer != null)
            {
                _dissolveRenderer.shadowCastingMode = _dissolveRendererShadowCastingMode;
                _isDissolveRendererShadowDisabled = false;
            }
        }

        // PORTED_RVA: 0x4ad502c
        public void SetPosition(global::UnityEngine.Vector3 instancePosition, global::UnityEngine.Quaternion instanceRotation, global::UnityEngine.Vector3 instanceScale)
        {
            Container.Transform.position = instancePosition;
            Container.MeshTransform.rotation = instanceRotation;
            Container.MeshTransform.localScale = instanceScale;
            UpdateBounds();
        }

        // PORTED_RVA: 0x4ad50e0
        public bool Deinit()
        {
            if (_isDisposed || !IsInitialized)
            {
                return false;
            }
            IsInitialized = false;
            bool hasDirtyState = _gathered || _isDisolve || _dissolved || _isDissolveOverride;
            bool canReuse = OnDeinit();
            if (hasDirtyState || !canReuse)
            {
                if (_dissolveRenderer != null)
                {
                    Object.Destroy(_dissolveRenderer.material);
                }
            }
            if (Container != null && Container.MiniMapIconCustom != null)
            {
                Object.Destroy(Container.MiniMapIconCustom);
                Container.MiniMapIconCustom = null;
                if (Container.MiniMapIconLive != null)
                {
                    Container.MiniMapIconLive.SetActive(true);
                }
            }
            bool result = !(hasDirtyState || !canReuse);
            Cleanup();
            return result;
        }

        // PORTED_RVA: 0x4ad52d4
        protected virtual bool OnDeinit()
        {
            return true;
        }

        // PORTED_RVA: 0x4ad52dc
        public override void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }
            _isDisposed = true;
            IsInitialized = false;
            if (_dissolveRenderer != null)
            {
                Object.Destroy(_dissolveRenderer.material);
            }
            GameObject target = Container?.GameObject != null ? Container.GameObject : (Container != null ? Container.gameObject : null);
            if (target != null)
            {
                Object.Destroy(target);
            }
            Cleanup();
            Container = null;
        }

        // PORTED_RVA: 0x4ad5484
        public LocationResourceController()
        {
        }
    }
}
