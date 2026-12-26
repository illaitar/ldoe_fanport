// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DogEnclosureStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Builder
{
    public class DogEnclosureStructureController : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureController
    {
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack, global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord> _dogsRecords = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack, global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack, global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord> _puppiesRecords = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack, global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord>();
        private const int _maxAdultDogsCount = 2;
        private const int _maxPuppyDogsCount = 3;
        private global::Assets.Core.Game.Battle.Builder.DogEnclosureStructureContainer _container;
        private global::Assets.Core.Models.Builder.Workbench.PetWorkbench _workbench;
        private global::Assets.Core.Game.Battle.Location.DogEnclosure.DogsEnclosureViewController _dogsEnclosureViewController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private global::Assets.Core.Any.ITimer _delayRebuildTimer = global::Assets.Core.Any.EmptyTimer.Instance;
        private global::Assets.Core.Any.SimpleCancellationToken _rebuildCancellationToken;

        // PORTED_RVA: 0x4c2a9f8
        public override string ControllerTag => "dogs";

        // PORTED_RVA: 0x4c2aa38
        public override float Radius => 0.6f;

        // PORTED_RVA: 0x4c2aa44
        public int AdultDogsCount => _dogsRecords.Count;

        // PORTED_RVA: 0x4c2aa94
        public int PuppyDogsCount => _puppiesRecords.Count;

        // PORTED_RVA: 0x4c2c328
        public DogEnclosureStructureController()
        {
        }

        // PORTED_RVA: 0x4c2aae4
        protected override void OnInit()
        {
            base.OnInit();
            _container = (global::Assets.Core.Game.Battle.Builder.DogEnclosureStructureContainer)Container;
            _dogsEnclosureViewController = new global::Assets.Core.Game.Battle.Location.DogEnclosure.DogsEnclosureViewController(Manager, _container.DogEnclosureViewContainer);
            _dogsEnclosureViewController.Activate();
            ClearDogsRecords(_dogsRecords);
            ClearDogsRecords(_puppiesRecords);
        }

        // PORTED_RVA: 0x4c2ae64
        protected override void OnAttach()
        {
            base.OnAttach();
            _workbench = (global::Assets.Core.Models.Builder.Workbench.PetWorkbench)WorkbenchFurniture.Workbench;
            bool isHome = BattleController.IsHome;
            _container.FeedUseController.Init(Manager, _workbench, Building, isHome);
            _container.BreedingController.Init(Manager, _workbench, Building, isHome);
            RefillPetViewRecords();
            UpdateDogsViewAsync();
            if (_container.BuilderHatchController != null)
            {
                _container.BuilderHatchController.SetLocked(!Manager.Player.GlobalMapMovement.InsideHomeLocation);
            }

            _workbench.InputInventories.InventoryParts[0].Cells[0].StackAdded += OnFoodAdded;
            _workbench.UpdateView += OnViewUpdated;
            _workbench.ChildAdded += OnChildAdded;
            _workbench.ChildUpgraded += OnChildAdded;
            _workbench.PetsCoupled += OnChildAdded;
            _usePoint = Building.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("use_point");
            _usePoint.UpdateProperty += OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4c2b890
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            base.OnSetPosition(position);
            UpdateDogsViewAsync();
        }

        // PORTED_RVA: 0x4c2b8ac
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return IsInitialized && BattleController.Location.Id == "home";
        }

        // PORTED_RVA: 0x4c2b92c
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c2b950
        protected override global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return _container.LookAtTransform.position;
        }

        // PORTED_RVA: 0x4c2b974
        private void OnViewUpdated()
        {
            RefillPetViewRecords();
            UpdateDogsViewAsync();
        }

        // PORTED_RVA: 0x4c2b98c
        private void OnChildAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.InventoryCellInfo cellInfo)
        {
            if (cellInfo.Cell.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
            {
                AddPetViewToEnclosure(stack);
                UpdateDogsViewAsync();
            }
        }

        // PORTED_RVA: 0x4c2ba78
        private void AddPetViewToEnclosure(global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
        {
            if (stack is global::Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack && !_dogsRecords.ContainsKey(stack))
            {
                if (AdultDogsCount >= _maxAdultDogsCount)
                {
                    return;
                }

                _dogsRecords.Add(stack, new global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord(stack));
                stack.OnColorChanged += OnColorChanged;
                return;
            }

            if (_puppiesRecords.ContainsKey(stack) || PuppyDogsCount >= _maxPuppyDogsCount)
            {
                return;
            }

            _puppiesRecords.Add(stack, new global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord(stack));
            stack.OnColorChanged += OnColorChanged;
        }

        // PORTED_RVA: 0x4c2bd28
        private void OnColorChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack, string oldColor, string newColor)
        {
            var record = new global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord(stack);
            if (stack is global::Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack)
            {
                _dogsRecords[stack] = record;
            }
            else
            {
                _puppiesRecords[stack] = record;
            }

            UpdateDogsViewAsync();
        }

        // PORTED_RVA: 0x4c2b48c
        private void RefillPetViewRecords()
        {
            ClearDogsRecords(_dogsRecords);
            ClearDogsRecords(_puppiesRecords);
            foreach (var stack in _workbench.OutputInventories.Stacks)
            {
                if (stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack petStack)
                {
                    AddPetViewToEnclosure(petStack);
                }
            }
        }

        // PORTED_RVA: 0x4c2b7e8
        private async void UpdateDogsViewAsync()
        {
            if (!_delayRebuildTimer.IsCompleted)
            {
                _delayRebuildTimer.Restart();
                return;
            }

            _delayRebuildTimer = Manager.ModelView.Timers.BuildTimer(0.1f, false);
            _rebuildCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            await _delayRebuildTimer.WaitForCompletion();
            if (!_rebuildCancellationToken.IsCancelled)
            {
                RebuildViewController();
            }
        }

        // PORTED_RVA: 0x4c2be0c
        private void RebuildViewController()
        {
            _dogsEnclosureViewController.DrawDogs(_dogsRecords.Values.ToArray(), _puppiesRecords.Values.ToArray());
        }

        // PORTED_RVA: 0x4c2bebc
        private void OnFoodAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            _dogsEnclosureViewController.FeedPuppies();
        }

        // PORTED_RVA: 0x4c2ac30
        private void ClearDogsRecords(global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack, global::Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord> dogsRecords)
        {
            foreach (var key in dogsRecords.Keys)
            {
                key.OnColorChanged -= OnColorChanged;
            }

            dogsRecords.Clear();
        }

        // PORTED_RVA: 0x4c2bed4
        public override void Dispose()
        {
            base.Dispose();
            _dogsEnclosureViewController.Deactivate();
            if (_rebuildCancellationToken != null)
            {
                _rebuildCancellationToken.Cancel();
            }

            if (_workbench == null)
            {
                return;
            }

            _workbench.InputInventories.InventoryParts[0].Cells[0].StackAdded -= OnFoodAdded;
            _workbench.UpdateView -= OnViewUpdated;
            _workbench.ChildAdded -= OnChildAdded;
            _workbench.ChildUpgraded -= OnChildAdded;
            _workbench.PetsCoupled -= OnChildAdded;
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }

            _container.FeedUseController.Dispose();
            _container.BreedingController.Dispose();
            ClearDogsRecords(_dogsRecords);
            ClearDogsRecords(_puppiesRecords);
        }
    }
}
