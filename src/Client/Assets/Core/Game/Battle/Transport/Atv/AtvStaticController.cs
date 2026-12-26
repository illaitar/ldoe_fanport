// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.AtvStaticController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public sealed class AtvStaticController : global::Assets.Core.Game.Battle.Transport.StaticTransportController
    {
        private global::Assets.Core.Game.Battle.Character.CharacterController _playerCharacterController;
        private bool _playerTargeting;
        private bool _robodogNear;
        private bool _isStorageOpen;
        private const float RobodogApproachRadiusSqr = 4f;
        private readonly int _openStorageAnimationTriggerKey;
        private readonly int _closeStorageAnimationTriggerKey;

        // PORTED_RVA: 0x4a67700
        // PORTED_RVA: 0x4a67708
        public global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController DragBoxController { get; private set; }

        // PORTED_RVA: 0x4a67710
        public global::Assets.Core.Game.Battle.Transport.Atv.AtvContainer AtvContainer => (global::Assets.Core.Game.Battle.Transport.Atv.AtvContainer)_container;

        // PORTED_RVA: 0x4a6776c
        protected override void OnInit(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            AtvContainer.BoxSlot.Init(battleController.BattleContext, manager, transportModel, isSelf);
            AtvContainer.GetOnTransportPointController.Init(battleController.BattleContext, manager, transportModel, isSelf);

            if (AtvContainer.InventoryPoints != null)
            {
                foreach (global::Assets.Core.Game.Battle.Transport.Atv.TransportInventoryUsePointController point in AtvContainer.InventoryPoints)
                {
                    point.Init(battleController.BattleContext, manager, transportModel, isSelf);
                }
            }

            transportModel.TransportDragBoxModel = AtvContainer.BoxSlot.LocationObject as global::Assets.Core.Models.Transport.TransportUsePointModel;

            if (battleController.Characters.TryGetValue(manager.Player.Character, out global::Assets.Core.Game.Battle.Character.CharacterController playerController))
            {
                AttachPlayerCharacterController(playerController);
            }
            else
            {
                battleController.LocationCharactersController.CharacterAdded += OnCharacterAdded;
            }
        }

        // PORTED_RVA: 0x4a67e6c
        public void RefreshUsePointPositions()
        {
            AtvContainer.GetOnTransportPointController.RefreshPosition(AtvContainer.GetOnTransportPointController.transform.position);
            foreach (global::Assets.Core.Game.Battle.Transport.Atv.TransportInventoryUsePointController point in AtvContainer.InventoryPoints)
            {
                point.RefreshPosition(point.transform.position);
            }
        }

        // PORTED_RVA: 0x4a67f80
        protected override void OnPositionChanged()
        {
            RefreshUsePointPositions();
        }

        // PORTED_RVA: 0x4a67f84
        private void OnCharacterAdded(global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            if (controller.Model != _manager.Player.Character)
            {
                return;
            }

            _battleController.LocationCharactersController.CharacterAdded -= OnCharacterAdded;
            AttachPlayerCharacterController(controller);
        }

        // PORTED_RVA: 0x4a67cbc
        private void AttachPlayerCharacterController(global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            _playerCharacterController = controller;
            _playerCharacterController.UseTargetChecker.OnVisionChange += OnTargetVisionChange;
            _playerCharacterController.UseTargetChecker.TriggerExit += OnTargetTriggerExit;
        }

        // PORTED_RVA: 0x4a68064
        private void OnTargetVisionChange(global::Assets.Core.Game.Battle.Target.IUseTargetController target)
        {
            if (_playerTargeting)
            {
                return;
            }

            if (target is global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController boxSlot && boxSlot == AtvContainer.BoxSlot)
            {
                _playerTargeting = true;
                RefreshStorage();
            }
        }

        // PORTED_RVA: 0x4a68228
        private void OnTargetTriggerExit(global::Assets.Core.Game.Battle.Target.IUseTargetController target)
        {
            if (!_playerTargeting)
            {
                return;
            }

            if (target is global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController boxSlot && boxSlot == AtvContainer.BoxSlot)
            {
                _playerTargeting = false;
                RefreshStorage();
            }
        }

        // PORTED_RVA: 0x4a68308
        private void Update()
        {
            _animationController.UpdateAnimations();
            UpdateRobodogProximity();
        }

        // PORTED_RVA: 0x4a68334
        private void UpdateRobodogProximity()
        {
            global::Assets.Core.Models.Pets.RobodogModel robodog = _manager.Player.RobodogModel;
            if (!robodog.IsActive || robodog.CharacterModel == null)
            {
                return;
            }

            global::UnityEngine.Vector3 slotPos = AtvContainer.BoxSlot.Transform.position;
            global::UnityEngine.Vector3 dogPos = robodog.CharacterModel.Position;
            float dx = dogPos.x - slotPos.x;
            float dz = dogPos.z - slotPos.z;
            bool near = dx * dx + dz * dz <= RobodogApproachRadiusSqr;
            if (_robodogNear == near)
            {
                return;
            }

            _robodogNear = near;
            RefreshStorage();
        }

        // PORTED_RVA: 0x4a68148
        private void RefreshStorage()
        {
            bool shouldBeOpen = _playerTargeting || _robodogNear;
            if (_isStorageOpen == shouldBeOpen)
            {
                return;
            }

            _isStorageOpen = shouldBeOpen;
            if (AtvContainer.Animator != null)
            {
                AtvContainer.Animator.SetTrigger(shouldBeOpen ? _openStorageAnimationTriggerKey : _closeStorageAnimationTriggerKey);
            }
        }

        // PORTED_RVA: 0x4a68410
        public override global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController GetBoxSlot()
        {
            return AtvContainer.BoxSlot;
        }

        // PORTED_RVA: 0x4a6842c
        private void DisposeDragBox()
        {
            if (DragBoxController != null)
            {
                DragBoxController.Dispose();
            }

            DragBoxController = null;
        }

        // PORTED_RVA: 0x4a684b8
        protected override void UpdateDragBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (stack == null)
            {
                DisposeDragBox();
                return;
            }

            global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view = _manager.References.DragBoxObjectViews[stack.Id];
            DragBoxController = _manager.CacheManager.Take<global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController>(global::Assets.Core.Manager.CacheType.Object, view.PoolId);
            DragBoxController.Init(_manager, view);
            DragBoxController.CachedTransform.SetParent(AtvContainer.BoxSlot.Container.DragBoxTransform, false);
        }

        // PORTED_RVA: 0x4a68658
        public override void Dispose()
        {
            _battleController.LocationCharactersController.CharacterAdded -= OnCharacterAdded;
            if (_playerCharacterController != null)
            {
                _playerCharacterController.UseTargetChecker.OnVisionChange -= OnTargetVisionChange;
                _playerCharacterController.UseTargetChecker.TriggerExit -= OnTargetTriggerExit;
            }

            DisposeDragBox();
            AtvContainer.BoxSlot.Dispose();
            AtvContainer.GetOnTransportPointController.Dispose();
            if (AtvContainer.InventoryPoints != null)
            {
                foreach (global::Assets.Core.Game.Battle.Transport.Atv.TransportInventoryUsePointController point in AtvContainer.InventoryPoints)
                {
                    point.Dispose();
                }
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4a68940
        public AtvStaticController()
        {
            _openStorageAnimationTriggerKey = global::UnityEngine.Animator.StringToHash("ATV_Backdoor_Open");
            _closeStorageAnimationTriggerKey = global::UnityEngine.Animator.StringToHash("ATV_Backdoor_Close");
        }
    }
}
