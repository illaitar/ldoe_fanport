// PORTED_CLASS: Assets.Core.Game.Battle.Builder.PlantStructureController
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class PlantStructureController : BuilderStructureControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        private PlantFurnitureBuilding _plantBuilding;
        private PlantLevelDescription _plantLevelDescription;
        private StructureView _plantStructView;
        private PlantStructureContainer _plantStructureContainer;
        private bool _isDisolve;
        private bool _dissolved;
        private PlantLevelContainer _instance;
        private string _instanceId;
        private float _dissolveTimer;
        private MaterialPropertyBlock _dissolvePropertyBlock;
        private static readonly int DissolveProp;

        // PORTED_RVA: 0x4c40108
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c40268
        public ILocationObject LocationObject => Building;

        // PORTED_RVA: 0x4c40270
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c40294
        public string ControllerTag => "workbench";

        // PORTED_RVA: 0x4c402d4
        public Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4c402ec
        public bool IsInitialized => InitedController;

        // PORTED_RVA: 0x4c402f4
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c41798
        static PlantStructureController()
        {
            DissolveProp = Shader.PropertyToID("_Dissolve");
        }

        // PORTED_RVA: 0x4c41740
        public PlantStructureController()
        {
        }

        // PORTED_RVA: 0x4c4030c
        public bool CheckUse(CharacterModel model = null)
        {
            return _plantBuilding.CanUse(BattleContext, model ?? Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c4035c
        protected override void OnInit()
        {
            base.OnInit();
            _plantStructureContainer = (PlantStructureContainer)Container;
            string rawMaterialId = Building is PlantFurnitureBuilding plantBuilding
                ? plantBuilding.CurrentPlantLevel.Id
                : _plantStructureContainer.DefaultRawMaterialId;
            UpdateView(rawMaterialId);
        }

        // PORTED_RVA: 0x4c407a8
        protected override void OnAttach()
        {
            _plantBuilding = (PlantFurnitureBuilding)Building;
            _plantStructView = Manager.References.FurnitureViews[Building.Id];
            _plantLevelDescription = _plantBuilding.CurrentPlantLevel;
            UpdateView(_plantLevelDescription.Id);
            _plantBuilding.OnAmountChanged += OnAmountChanged;
            UpdateByAmount(_plantBuilding.Amount);
        }

        // PORTED_RVA: 0x4c40a98
        public override bool CanBeSelected()
        {
            if (_isDisolve)
            {
                return false;
            }

            return _plantLevelDescription.BuilderInteractRequirement.Check(Manager.Player, null);
        }

        // PORTED_RVA: 0x4c40b74
        private void OnAmountChanged(int old, int newAmount)
        {
            UpdateByAmount(newAmount);
        }

        // PORTED_RVA: 0x4c409e4
        private void UpdateByAmount(int newAmount)
        {
            if (newAmount > 0 || _isDisolve)
            {
                return;
            }

            _isDisolve = true;
            if (!string.IsNullOrEmpty(_plantStructView.DisolveSound))
            {
                Manager.SoundManager.PlaySound(_plantStructView.DisolveSound, Container.Transform, false, 0f);
            }

            SetDissolved(true);
            CallOnGathered();
            Container.Collider.enabled = false;
        }

        // PORTED_RVA: 0x4c40b7c
        public void SetGathered()
        {
            SetDissolved(true);
            CallOnGathered();
        }

        // PORTED_RVA: 0x4c40b98
        private void SetDissolved(bool dissolved)
        {
            _dissolved = dissolved;
            if (!dissolved)
            {
                foreach (var renderer in _instance.MainRenderers)
                {
                    renderer.enabled = false;
                }

                if (_instance.Rigidbody != null)
                {
                    _instance.Rigidbody.isKinematic = true;
                    _instance.Transform.localPosition = Vector3.zero;
                    _instance.Transform.localRotation = Quaternion.identity;
                }

                _dissolveTimer = 0f;
                foreach (var renderer in _instance.MainRenderers)
                {
                    SetDissolve(renderer, 0f);
                }
            }
            else
            {
                foreach (var renderer in _instance.MainRenderers)
                {
                    renderer.enabled = true;
                }

                foreach (var renderer in _instance.RemainRenderers)
                {
                    renderer.enabled = true;
                }

                if (_instance.Rigidbody == null)
                {
                    return;
                }

                _instance.Rigidbody.isKinematic = false;
                float angle = UnityEngine.Random.Range(_plantStructureContainer.FallDirection.x, _plantStructureContainer.FallDirection.y);
                Vector3 torque = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                _instance.Rigidbody.AddTorque(torque * 0.5f, ForceMode.Impulse);
            }
        }

        // PORTED_RVA: 0x4c4119c
        private void CallOnGathered()
        {
            if (Container.MiniMapIconLive != null)
            {
                Container.MiniMapIconLive.SetActive(false);
            }

            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c41340
        public void Update()
        {
            if (_dissolved)
            {
                Dissolve();
            }
        }

        // PORTED_RVA: 0x4c41350
        private void Dissolve()
        {
            _dissolveTimer = Mathf.MoveTowards(_dissolveTimer, 1f, _plantStructureContainer.DissolveSpeed * Time.deltaTime);
            float value = Mathf.Clamp01((1f - Mathf.Cos(_dissolveTimer * Mathf.PI * 0.5f)) * 2f - 1f);
            foreach (var renderer in _instance.MainRenderers)
            {
                SetDissolve(renderer, value);
            }

            if (_dissolveTimer >= 1f)
            {
                SetDissolved(false);
            }
        }

        // PORTED_RVA: 0x4c40498
        private void UpdateView(string rawMaterialId)
        {
            if (_instance != null && _instanceId == rawMaterialId)
            {
                return;
            }

            if (_instance != null)
            {
                UnityEngine.Object.Destroy(_instance.gameObject);
            }

            var rawMaterialPrefab = GetRawMaterialPrefab(rawMaterialId);
            if (rawMaterialPrefab == null)
            {
                return;
            }

            _instance = UnityEngine.Object.Instantiate(rawMaterialPrefab.Prefab, _plantStructureContainer.Parent.transform).GetComponent<PlantLevelContainer>();
            _instanceId = rawMaterialId;
            Container.Renderers.Clear();
            Container.Renderers.Add(_plantStructureContainer.CombineRenderer);
            Container.Renderers.AddRange(_instance.MainRenderers);
            Container.Renderers.AddRange(_instance.RemainRenderers);
            Container.DefaultMaterial = rawMaterialPrefab.Material;
            Container.DisabledMaterial = rawMaterialPrefab.DisabledMaterial;
            Container.DraftAvailableMaterial = rawMaterialPrefab.DraftAvailableMaterial;
            Container.DraftUnavailableMaterial = rawMaterialPrefab.DraftUnavailableMaterial;
        }

        // PORTED_RVA: 0x4c41534
        private RawMaterialPrefab GetRawMaterialPrefab(string rawMaterialId)
        {
            foreach (var prefab in _plantStructureContainer.RawMaterialPrefabs)
            {
                if (prefab.Id == rawMaterialId)
                {
                    return prefab;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4c41694
        protected override void OnDestroyGameObject()
        {
        }

        // PORTED_RVA: 0x4c41698
        public override void Dispose()
        {
            base.Dispose();
            StopAllCoroutines();
            if (_plantBuilding != null)
            {
                _plantBuilding.OnAmountChanged -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x4c41250
        private void SetDissolve(Renderer renderer, float value)
        {
            if (_dissolvePropertyBlock == null)
            {
                _dissolvePropertyBlock = new MaterialPropertyBlock();
            }

            renderer.GetPropertyBlock(_dissolvePropertyBlock);
            _dissolvePropertyBlock.SetFloat(DissolveProp, value);
            renderer.SetPropertyBlock(_dissolvePropertyBlock);
        }
    }
}
