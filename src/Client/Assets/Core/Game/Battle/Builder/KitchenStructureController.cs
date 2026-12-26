// PORTED_CLASS: Assets.Core.Game.Battle.Builder.KitchenStructureController
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class KitchenStructureController : FuelWorkbenchStructureController
    {
        private KitchenStructureContainer _container;
        private IWorkbench _workbench;

        // PORTED_RVA: 0x4c39f20
        public override float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c39f44
        public override string ControllerTag => GetTag("kitchen");

        // PORTED_RVA: 0x4c39f90
        public override Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c39fa8
        public override Collider Collider => Container.UseCollider;

        // PORTED_RVA: 0x4c3ace0
        public KitchenStructureController()
        {
        }

        // PORTED_RVA: 0x4c39fc0
        protected override void OnAttach()
        {
            _container = (KitchenStructureContainer)Container;
            base.OnAttach();
            _workbench = WorkbenchFurniture.Workbench;
            UpdateState();
            _workbench.OutputInventories.InventoryChanged += DishChanged;
            _workbench.Changed += BuildingChanged;
        }

        // PORTED_RVA: 0x4c3a6a8
        public override void TransparentStructure()
        {
            base.TransparentStructure();
            UpdateState();
        }

        // PORTED_RVA: 0x4c3a6c4
        public override void ShowStructure()
        {
            base.ShowStructure();
            UpdateState();
        }

        // PORTED_RVA: 0x4c3a6e0
        protected override bool OnUpdateWorkbench()
        {
            bool updated = base.OnUpdateWorkbench();
            if (updated)
            {
                UpdateState();
            }

            return updated;
        }

        // PORTED_RVA: 0x4c3a714
        private void BuildingChanged(IWorkbench workbench)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4c3a718
        private void DishChanged(IInventories inventories)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4c3a298
        private void UpdateState()
        {
            if (_workbench.Working)
            {
                ShowCooking();
                return;
            }

            var cell = _workbench.OutputInventories.InventoryParts[0].Cells[0];
            if (cell.IsEmpty())
            {
                ShowEmpty();
            }
            else if (cell.Stack.GetDescription().Tags.Contains("food"))
            {
                ShowDelicious();
            }
            else
            {
                ShowTrash();
            }
        }

        // PORTED_RVA: 0x4c3a814
        private void ShowDelicious()
        {
            _container.Cap.SetSafeActive(false);
            _container.GoodDish.SetSafeActive(true);
            _container.BadDish.SetSafeActive(false);
            _container.CookingFX.SetSafeActive(false);
            CapDancingAnimation(false);
        }

        // PORTED_RVA: 0x4c3a890
        private void ShowTrash()
        {
            _container.Cap.SetSafeActive(false);
            _container.GoodDish.SetSafeActive(false);
            _container.BadDish.SetSafeActive(true);
            _container.CookingFX.SetSafeActive(false);
            CapDancingAnimation(false);
        }

        // PORTED_RVA: 0x4c3a798
        private void ShowEmpty()
        {
            _container.Cap.SetSafeActive(true);
            _container.GoodDish.SetSafeActive(false);
            _container.BadDish.SetSafeActive(false);
            _container.CookingFX.SetSafeActive(false);
            CapDancingAnimation(false);
        }

        // PORTED_RVA: 0x4c3a71c
        private void ShowCooking()
        {
            _container.Cap.SetSafeActive(true);
            _container.GoodDish.SetSafeActive(false);
            _container.BadDish.SetSafeActive(false);
            _container.CookingFX.SetSafeActive(true);
            CapDancingAnimation(true);
        }

        // PORTED_RVA: 0x4c3a958
        protected override void PlaySound()
        {
            _sound = Manager.SoundManager.PlaySound("sounds_other_fire", Container.Transform, 0f);
        }

        // PORTED_RVA: 0x4c3a90c
        private void CapDancingAnimation(bool isCooking)
        {
            if (isCooking)
            {
                _container.CapAnimator.Play(false, null);
            }
            else
            {
                _container.CapAnimator.Stop();
            }
        }

        // PORTED_RVA: 0x4c3a9d8
        public override bool CheckUse(CharacterModel model = null)
        {
            if (IsSiege && Building.IsBroken)
            {
                return !IsSiege;
            }

            return true;
        }

        // PORTED_RVA: 0x4c3aaa0
        public override void Dispose()
        {
            base.Dispose();
            if (_workbench == null)
            {
                return;
            }

            _workbench.OutputInventories.InventoryChanged -= DishChanged;
            _workbench.Changed -= BuildingChanged;
        }
    }
}
