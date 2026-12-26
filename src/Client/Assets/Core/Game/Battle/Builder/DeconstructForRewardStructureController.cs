// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DeconstructForRewardStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class DeconstructForRewardStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Builder.Building.DeconstructForRewardFurnitureBuilding _furnitureBuilding;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Game.Battle.Builder.DeconstructForRewardStructureContainer _deconstructForRewardContainer;
        private global::Assets.Core.Models.Resources.LimitedResource _durabilityResource;
        private global::Assets.Core.Any.SimpleCancellationToken _cancellationToken;
        // PORTED_RVA: 0x4c26fd0
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;
        // PORTED_RVA: 0x4c27130
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c27140
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => Building;

        // PORTED_RVA: 0x4c27148
        public override global::UnityEngine.Collider UseCollider => Container.Collider;

        // PORTED_RVA: 0x4c27160
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c27184
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c2719c
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c271b4
        public string ControllerTag => Building.IsBroken ? "repair_furniture" : "furniture";

        // PORTED_RVA: 0x4c27200
        protected override void OnInit()
        {
            base.OnInit();
            _deconstructForRewardContainer = (global::Assets.Core.Game.Battle.Builder.DeconstructForRewardStructureContainer)Container;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", BuilderController.LocationModel);
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c27340
        protected override void OnAttach()
        {
            _furnitureBuilding = (global::Assets.Core.Models.Builder.Building.DeconstructForRewardFurnitureBuilding)Building;
            _durabilityResource = _furnitureBuilding.Get<global::Assets.Core.Models.Resources.IResourceCollection>("resources").Get<global::Assets.Core.Models.Resources.LimitedResource>("durability");
            _durabilityResource.AmountChanged += OnDurabilityChanged;
            if (_durabilityResource.GetAmount() <= 0.0)
            {
                _ = DisassembleBuilding(BattleController);
            }
        }

        // PORTED_RVA: 0x4c27580
        private async void OnDurabilityChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            global::Assets.Core.Models.Builder.Building.DeconstructForRewardBuildingDescription description = (global::Assets.Core.Models.Builder.Building.DeconstructForRewardBuildingDescription)_furnitureBuilding.Description;
            if (newValue > 0.0)
            {
                global::System.Collections.Generic.List<string> sounds = description.DeconstructSound;
                if (sounds.Count > 0)
                {
                    string sound = sounds[global::UnityEngine.Random.Range(0, sounds.Count)];
                    Manager.SoundManager.PlaySound(sound, _deconstructForRewardContainer);
                }

                return;
            }

            Manager.SoundManager.PlaySound(description.DisassembleSound, _deconstructForRewardContainer);
            _cancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(global::System.Threading.Tasks.Task.Delay((int)(description.DestroyTime * 1000f)));
            if (!_cancellationToken.IsCancelled)
            {
                await DisassembleBuilding(BattleController);
            }
        }

        // PORTED_RVA: 0x4c27634
        protected override void OnUpdateViewState(int viewState)
        {
            base.OnUpdateViewState(viewState);
            if (((global::Assets.Core.Models.Builder.Building.DeconstructForRewardBuildingDescription)_furnitureBuilding.Description).PartialDisassembleSounds.TryGetValue(viewState, out string sound))
            {
                Manager.SoundManager.PlaySound(sound, _deconstructForRewardContainer);
            }
        }

        // PORTED_RVA: 0x4c27788
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c277a8
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = null)
        {
            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c27878
        public override void Dispose()
        {
            IsInitialized = false;
            base.Dispose();
            if (_durabilityResource != null)
            {
                _durabilityResource.AmountChanged -= OnDurabilityChanged;
            }

            if (_cancellationToken != null)
            {
                _cancellationToken.Cancel();
            }

            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c27964
        public DeconstructForRewardStructureController()
        {
        }
    }
}
