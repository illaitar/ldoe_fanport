// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TurretStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TurretStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Builder.ICollectionStructure, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController, global::Assets.Core.Game.Battle.Builder.ICollectionCompleteFx
    {
        private global::Assets.Core.Models.Characters.CharacterModel _turretCharacter;
        private global::Assets.Core.Game.Battle.Builder.TurretStructureContainer _turretContainer;
        private global::Assets.Core.Models.Builder.Building.TurretBuilding _turretBuilding;
        private global::Assets.Core.Models.Builder.Collections.IBuildingCollection _buildingCollection;

        // PORTED_RVA: 0x4c4c390
        // PORTED_RVA: 0x4c4c440
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c4c4f0
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _turretBuilding;

        // PORTED_RVA: 0x4c4c4f8
        public override global::UnityEngine.Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c4c510
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c4c534
        public virtual string ControllerTag => "builder_turret";

        // PORTED_RVA: 0x4c4c574
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c4c58c
        // PORTED_RVA: 0x4c4c594
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c4c59c
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c4da38
        public TurretStructureController()
        {
        }

        // PORTED_RVA: 0x4c4c5b4
        protected override void OnInit()
        {
            _turretContainer = (global::Assets.Core.Game.Battle.Builder.TurretStructureContainer)Container;
            _turretContainer.Range.enabled = false;
        }

        // PORTED_RVA: 0x4c4c684
        public override void SetVisible(bool state)
        {
            base.SetVisible(state);
            var turretContainer = (global::Assets.Core.Game.Battle.Character.HomeTurretContainer)BattleController.Characters[_turretCharacter].CharacterContainer;
            turretContainer.SetActiveRenderrers(state);
        }

        // PORTED_RVA: 0x4c4c7b0
        protected override void OnAttach()
        {
            IsInitialized = true;
            _turretBuilding = (global::Assets.Core.Models.Builder.Building.TurretBuilding)Building;
            _buildingCollection = Building.Get<global::Assets.Core.Models.Builder.Collections.IBuildingCollection>("collection");
            _buildingCollection.Completed += BuildingCollectionOnCompleted;
            HideBuilding();
            _turretCharacter = GetTurretCharacter();
            _turretCharacter.InitPosition();
            _turretContainer.RotatorController.OnSetRotation += OnSetRotation;
        }

        // PORTED_RVA: 0x4c4cab4
        private global::Assets.Core.Models.Characters.CharacterModel GetTurretCharacter()
        {
            var turret = BuilderController.LocationModel.Characters.GetItem(_turretBuilding.AvatarIndex);
            if (turret != null)
            {
                return turret;
            }

            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("building", _turretBuilding);
            args.AddEntity("location", BuilderController.LocationModel);
            args.AddEntity("player", Manager.Player);
            _turretBuilding.GetTypedDescription<global::Assets.Core.Models.Builder.Building.TurretBuildingDescription>().RespawnReward.Award(Manager.Player, args);
            return BuilderController.LocationModel.Characters.GetItem(_turretBuilding.AvatarIndex);
        }

        // PORTED_RVA: 0x4c4ccd4
        private async void BuildingCollectionOnCompleted(global::Assets.Core.Models.Builder.Collections.IBuildingCollection collection)
        {
            var building = Building;
            var builderController = BuilderController;
            var description = building.GetTypedDescription<global::Assets.Core.Models.Builder.Building.TurretBuildingDescription>();
            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("pos_x", Container.UseTransform.position.x);
            args.AddDouble("pos_y", Container.UseTransform.position.y);
            args.AddDouble("pos_z", Container.UseTransform.position.z);
            args.AddDouble("rotation", Container.UseTransform.localEulerAngles.y);
            args.AddEntity("location", builderController.LocationModel);
            args.AddEntity("building", building);
            description.RemoveReward.Award(Manager.Player, args);
            _ = builderController.FurnitureDestroyInModel(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(building.X, building.Y), true, false);
            var coords = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(building.X, building.Y);
            if (!string.IsNullOrEmpty(description.ReplaceFurnitureId))
            {
                var structureView = Manager.References.FurnitureViews[description.ReplaceFurnitureId];
                int rotationIndex = building.RotationIndex;
                var (check, newBuilding) = await builderController.CompleteFurnitureBuildingInModel(structureView, rotationIndex, coords);
                if (check == global::Assets.Core.Models.Builder.ECheckBuilding.OK)
                {
                    builderController.CompleteBuildingByCoords(newBuilding, structureView, coords, rotationIndex);
                }
            }

            Manager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
        }

        // PORTED_RVA: 0x4c4cd80
        public override void SetSelected(bool value)
        {
            base.SetSelected(value);
            if (!BattleController.Characters.ContainsKey(_turretCharacter))
            {
                return;
            }

            var turretContainer = (global::Assets.Core.Game.Battle.Character.HomeTurretContainer)BattleController.Characters[_turretCharacter].CharacterContainer;
            turretContainer.SetSelected(value);
            _turretContainer.Range.enabled = value;
        }

        // PORTED_RVA: 0x4c4cf5c
        public override void SetDraft(bool value)
        {
            base.SetDraft(value);
            _turretContainer.Range.enabled = value;
        }

        // PORTED_RVA: 0x4c4cf9c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            var locDesc = Manager.References.LocationObjectDescriptions[_turretBuilding.Id];
            foreach (var checkerId in locDesc.UseSelectCheckers)
            {
                var checker = Manager.References.LocationObjectCheckers[checkerId];
                if (checker.Check(BattleController.BattleContext, model, _turretBuilding, global::Assets.Core.Models.Users.Reasoner.EmptyReasoner.Default))
                {
                    return true;
                }
            }

            if (locDesc.UseSelectCheckers.Count != 0)
            {
                return false;
            }

            return BattleController.IsHome || StructureView.UseLocations.Contains(BattleController.Location.Id);
        }

        // PORTED_RVA: 0x4c4d380
        private void ShowBuilding()
        {
            if (!_turretContainer.Mesh.activeSelf)
            {
                _turretContainer.Mesh.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4c4ca94
        private void HideBuilding()
        {
            if (_turretContainer.Mesh.activeSelf)
            {
                _turretContainer.Mesh.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4c4d3a0
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            base.OnSetPosition(position);
            _turretCharacter.SetPosition(position, false, false, true);
            if (BattleController.Characters.ContainsKey(_turretCharacter))
            {
                BattleController.Characters[_turretCharacter].CharacterContainer.Transfrom.position = position;
            }

            float currentAngle = Container.RotatorController.CurrentAngle;
            _turretCharacter.SetRotation(new global::UnityEngine.Vector3(0f, currentAngle, 0f), true);
            _turretCharacter.Stats["base_angle"].SetAmount(currentAngle);
        }

        // PORTED_RVA: 0x4c4d6ac
        private void OnSetRotation(float angle)
        {
            if (_turretCharacter == null)
            {
                return;
            }

            _turretCharacter.SetRotation(new global::UnityEngine.Vector3(0f, angle, 0f), true);
            _turretCharacter.Stats["base_angle"].SetAmount(angle);
        }

        // PORTED_RVA: 0x4c4d82c
        protected override void OnDestroyGameObject()
        {
            Detach();
            ShowBuilding();
        }

        // PORTED_RVA: 0x4c4d9e8
        public void CompleteFx(bool isCompleted, global::System.Collections.Generic.List<string> completedItem)
        {
        }

        // PORTED_RVA: 0x4c4d9ec
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            Detach();
            ShowBuilding();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c4d844
        private void Detach()
        {
            if (_turretContainer != null)
            {
                _turretContainer.RotatorController.OnSetRotation -= OnSetRotation;
            }

            if (_buildingCollection != null)
            {
                _buildingCollection.Completed -= BuildingCollectionOnCompleted;
            }
        }
    }
}
