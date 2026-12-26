// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DummyStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Builder
{
    public class DummyStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Builder.IUsedStructureController
    {
        private global::Assets.Core.Models.Builder.Building.DummyBuilding _dummyBuilding;
        private global::Assets.Core.Game.Battle.Builder.DummyStructureContainter _containter;
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell> _taggedEquip;
        private global::System.Collections.Generic.List<global::UnityEngine.Renderer> _renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        private global::Assets.Core.Game.Battle.Character.CharacterContainer _characterContainer;
        private global::UnityEngine.Vector3 _cachedPosition;
        private global::UnityEngine.Quaternion _cachedRotation;
        private static readonly int PoseIndex;
        private static readonly int MainTex;
        private static readonly int EmitTex;
        private static readonly int EmitValue;
        private global::System.Collections.Generic.IList<global::UnityEngine.GameObject> _customPreviews = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        private global::Assets.Core.Game.Battle.Character.CharacterGenerationData _currentView;

        // PORTED_RVA: 0x4c30d18
        // PORTED_RVA: 0x4c30dc8
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c30e78
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => Building;

        // PORTED_RVA: 0x4c30e80
        public float Radius => 0.7f;

        // PORTED_RVA: 0x4c30e8c
        public string ControllerTag => Building.Id;

        // PORTED_RVA: 0x4c30f2c
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c30f44
        public global::UnityEngine.Collider Collider => Container.UseCollider;

        // PORTED_RVA: 0x4c30f5c
        // PORTED_RVA: 0x4c30f64
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c337dc
        static DummyStructureController()
        {
            PoseIndex = global::UnityEngine.Animator.StringToHash("DummyPose");
            MainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");
            EmitTex = global::UnityEngine.Shader.PropertyToID("_EmitTex");
            EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c336dc
        public DummyStructureController()
        {
        }

        // PORTED_RVA: 0x4c30f6c
        protected override void OnInit()
        {
            base.OnInit();
            IsInitialized = true;
            _containter = (global::Assets.Core.Game.Battle.Builder.DummyStructureContainter)Container;
        }

        // PORTED_RVA: 0x4c31030
        protected override void OnAttach()
        {
            _dummyBuilding = (global::Assets.Core.Models.Builder.Building.DummyBuilding)Building;
            Attach();
            BuildTaggedEquip();
            UpdateView();
        }

        // PORTED_RVA: 0x4c310fc
        private void Attach()
        {
            _dummyBuilding.Inventories.InventoryParts[0].Changed += OnInventoryChanged;
            _dummyBuilding.OnPoseChanged += OnPoseChanged;
            _dummyBuilding.OnGenderChanged += OnGenderChanged;
        }

        // PORTED_RVA: 0x4c31710
        private void Detach()
        {
            if (_dummyBuilding == null)
            {
                return;
            }

            _dummyBuilding.Inventories.InventoryParts[0].Changed -= OnInventoryChanged;
            _dummyBuilding.OnPoseChanged -= OnPoseChanged;
            _dummyBuilding.OnGenderChanged -= OnGenderChanged;
        }

        // PORTED_RVA: 0x4c318f4
        public override void SetVisible(bool state)
        {
            base.SetVisible(state);
            if (state)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4c3192c
        private void OnGenderChanged(int obj)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c31930
        private void OnPoseChanged(int obj)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c316a0
        private void UpdateView()
        {
            if (_dummyBuilding.IsBroken)
            {
                return;
            }

            GenerateDummyBody();
            SetAnimationPose();
        }

        // PORTED_RVA: 0x4c320e8
        private void SetAnimationPose()
        {
            foreach (var characterContainer in _containter.CharacterContainers)
            {
                characterContainer.Animator.SetInteger(PoseIndex, _dummyBuilding.Pose);
            }
        }

        // PORTED_RVA: 0x4c31934
        private void GenerateDummyBody()
        {
            BattleController.CharacterGenerationController.ReleaseBody(_currentView);
            var customizationDialog = Manager.References.Dialogs["customization"];
            var customizationView = new global::Assets.Core.Game.Dialogs.Customization.CustomizationViewDescription(customizationDialog.Params);
            int gender = _dummyBuilding.Gender;
            _currentView = new global::Assets.Core.Game.Battle.Character.CharacterGenerationData(
                customizationView,
                gender,
                0,
                0,
                -1,
                -1,
                GetHeadPartBodypart(),
                GetMaskPartBodypart(),
                GetSkinnedBodypart(gender, global::Assets.Core.Models.Characters.Views.BodyPartTypes.CHEST, _dummyBuilding.Skins),
                GetSkinnedBodypart(gender, global::Assets.Core.Models.Characters.Views.BodyPartTypes.LEGS, _dummyBuilding.Skins),
                GetPartBodypart(global::Assets.Core.Models.Characters.Views.BodyPartTypes.BOOTS),
                GetSkinnedBodypart(gender, global::Assets.Core.Models.Characters.Views.BodyPartTypes.BACKPACK, _dummyBuilding.Skins, -1));

            foreach (var cc in _containter.CharacterContainers)
            {
                cc.MeshRenderer.enabled = false;
            }

            var container = _containter.CharacterContainers[gender];
            container.MeshRenderer.enabled = true;
            var renderers = new global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer>
            {
                container.MeshRenderer
            };
            BattleController.CharacterGenerationController.GenerateBody(renderers, _currentView, true, true, true);
            _characterContainer = container;

            var sharedMaterial = container.MeshRenderer.sharedMaterial;
            global::UnityEngine.Texture mainTex = sharedMaterial != null ? sharedMaterial.GetTexture(MainTex) : null;
            global::UnityEngine.Texture emitTex = sharedMaterial != null ? sharedMaterial.GetTexture(EmitTex) : null;
            float emitValue = sharedMaterial != null ? sharedMaterial.GetFloat(EmitValue) : 0f;

            container.MeshRenderer.material = _containter.DummyMaterial;
            var block = new global::UnityEngine.MaterialPropertyBlock();
            block.SetTexture(MainTex, mainTex);
            block.SetFloat(EmitValue, emitValue);
            if (emitTex != null)
            {
                block.SetTexture(EmitTex, emitTex);
            }

            container.MeshRenderer.SetPropertyBlock(block);
            container.MeshRenderer.material.SetOverrideTag("XRay", "Empty");
            container.MeshRenderer.material.SetShaderPassEnabled("XRay", false);
            CreateCustomPreviewForAllSkins(container);
        }

        // PORTED_RVA: 0x4c32c80
        private void DestroyPreviousCustomPreviews()
        {
            foreach (var preview in _customPreviews)
            {
                global::UnityEngine.Object.Destroy(preview);
            }

            _customPreviews.Clear();
        }

        // PORTED_RVA: 0x4c32a44
        private void CreateCustomPreviewForAllSkins(global::Assets.Core.Game.Battle.Character.CharacterContainer characterContainer)
        {
            foreach (var pair in _dummyBuilding.Skins)
            {
                if (_taggedEquip[pair.Key].IsEmpty())
                {
                    continue;
                }

                var skinView = Manager.References.CharacterSkinViewDescriptions[pair.Value];
                CreateCustomPreviewObject(skinView, characterContainer.AnimatorController.CustomBackpackTransform);
            }
        }

        // PORTED_RVA: 0x4c32fc4
        private void CreateCustomPreviewObject(global::Assets.Core.Models.Characters.Skins.Descriptions.View.ICharacterSkinViewDescription skinView, global::UnityEngine.Transform parentTransform)
        {
            if (skinView.CustomSkinPreviewSettings.IsEmpty)
            {
                return;
            }

            string prefabId = skinView.CustomSkinPreviewSettings.PrefabId;
            var prefab = Manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.GameObject>(prefabId);
            var instance = global::UnityEngine.Object.Instantiate(prefab, parentTransform);
            instance.transform.localPosition += skinView.CustomSkinPreviewSettings.PositionOffset;
            instance.transform.localRotation = global::UnityEngine.Quaternion.Euler(skinView.CustomSkinPreviewSettings.RotationOffset);
            instance.ChangeLayers(global::UnityEngine.LayerMask.NameToLayer("ShadowCasterDynamic"));
            _customPreviews.Add(instance);
        }

        // PORTED_RVA: 0x4c328a4
        private int GetPartBodypart(string part, int empty = 0)
        {
            var stack = _taggedEquip[part].Stack;
            if (stack == null || stack.IsEmpty())
            {
                return empty;
            }

            return Manager.References.InventoryStackViews[stack.Id].Bodypart;
        }

        // PORTED_RVA: 0x4c325e4
        private int GetSkinnedBodypart(int gender, string part, global::System.Collections.Generic.IDictionary<string, string> skins, int empty = 0)
        {
            var stack = _taggedEquip[part].Stack;
            if (stack == null || stack.IsEmpty())
            {
                return empty;
            }

            int defaultBodypart = Manager.References.InventoryStackViews[stack.Id].Bodypart;
            string skinId = skins.GetValue(part);
            if (string.IsNullOrEmpty(skinId))
            {
                return defaultBodypart;
            }

            return Manager.References.CharacterSkinViewDescriptions[skinId].GetBodyPartPreview(gender, part, defaultBodypart);
        }

        // PORTED_RVA: 0x4c32284
        private int GetHeadPartBodypart()
        {
            var stack = _taggedEquip["head"].Stack;
            if (stack == null || stack.IsEmpty())
            {
                return -1;
            }

            var view = Manager.References.InventoryStackViews[stack.Id];
            return view.IsHeadMask ? -1 : view.Bodypart;
        }

        // PORTED_RVA: 0x4c32434
        private int GetMaskPartBodypart()
        {
            var stack = _taggedEquip["head"].Stack;
            if (stack == null || stack.IsEmpty())
            {
                return -1;
            }

            var view = Manager.References.InventoryStackViews[stack.Id];
            return view.IsHeadMask ? view.Bodypart : -1;
        }

        // PORTED_RVA: 0x4c312cc
        public void BuildTaggedEquip()
        {
            _taggedEquip = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell>();
            foreach (var inventory in _dummyBuilding.Inventories.InventoryParts)
            {
                foreach (var cell in inventory.Cells)
                {
                    var tagCell = (global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell)cell;
                    _taggedEquip[tagCell.Tag] = tagCell;
                }
            }
        }

        // PORTED_RVA: 0x4c33528
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c3352c
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c3354c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c3361c
        public void StartFx()
        {
        }

        // PORTED_RVA: 0x4c33620
        public void StopFx()
        {
        }

        // PORTED_RVA: 0x4c33624
        public override void Dispose()
        {
            if (_currentView.Clothes != null)
            {
                BattleController.CharacterGenerationController.ReleaseBody(_currentView);
                _currentView = default;
            }

            base.Dispose();
            DestroyPreviousCustomPreviews();
            Detach();
            _dummyBuilding = null;
            _characterContainer = null;
            IsInitialized = false;
        }
    }
}
