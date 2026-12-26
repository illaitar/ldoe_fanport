// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Builder.Workbench;
using UnityEngine;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronStructureController : WorkbenchStructureController
    {
        private StPatrickCauldronStructureContainer _container;
        private StPatrickCauldronWorkbench _workbench;
        private StPatrickCauldronController _cauldronController;
        private int _currentWorkState;

        // PORTED_RVA: 0x485f20c
        protected override void OnInit()
        {
            base.OnInit();
            _container = (StPatrickCauldronStructureContainer)Container;
        }

        // PORTED_RVA: 0x485f2d0
        protected override void OnAttach()
        {
            base.OnAttach();
            _workbench = (StPatrickCauldronWorkbench)WorkbenchFurniture.Workbench;
            _cauldronController = new StPatrickCauldronController(BuilderController.LocationModel, _container);
            _cauldronController.Activate();
            _workbench.Changed += BuildingChanged;
            UpdateState(true);
        }

        // PORTED_RVA: 0x485f484
        protected override void OnSetPosition(Vector3 position)
        {
            base.OnSetPosition(position);
            UpdateState(true);
        }

        // PORTED_RVA: 0x485f4ac
        private void BuildingChanged(IWorkbench workbench)
        {
            UpdateState(false);
        }

        // PORTED_RVA: 0x485f45c
        private void UpdateState(bool isInit)
        {
            SetBuildingState();
            SetCauldronState(isInit);
        }

        // PORTED_RVA: 0x485f4c8
        private void SetBuildingState()
        {
            if (!_workbench.OutputInventories.IsEmpty())
            {
                SetLootState();
                return;
            }

            if (_workbench.Working)
            {
                SetWorkingState();
                return;
            }

            SetDefaultState();
        }

        // PORTED_RVA: 0x485f5c4
        private void SetCauldronState(bool isInit)
        {
            if (_cauldronController == null)
            {
                return;
            }

            if (!_workbench.OutputInventories.IsEmpty())
            {
                _cauldronController.SetState(StPatrickCauldronController.CauldronStates.Loot, isInit);
                return;
            }

            if (_workbench.Working)
            {
                _cauldronController.SetState(StPatrickCauldronController.CauldronStates.Working, isInit);
                return;
            }

            _cauldronController.SetState(StPatrickCauldronController.CauldronStates.Default, isInit);
        }

        // PORTED_RVA: 0x485f734
        private void SetDefaultState()
        {
            _currentWorkState = 0;
            UpdateViewState();
        }

        // PORTED_RVA: 0x485f728
        private void SetWorkingState()
        {
            _currentWorkState = 1;
            UpdateViewState();
        }

        // PORTED_RVA: 0x485f71c
        private void SetLootState()
        {
            _currentWorkState = 2;
            UpdateViewState();
        }

        // PORTED_RVA: 0x485f73c
        private void UpdateViewState()
        {
            if (_container.ViewState != null)
            {
                _container.ViewState.State = _currentWorkState;
            }
        }

        // PORTED_RVA: 0x485f7d8
        public override void BlueprintViewChanded(bool selectable)
        {
            SetBuildingState();
        }

        // PORTED_RVA: 0x485f7dc
        protected override void OnUpdateViewState(int viewState)
        {
            base.OnUpdateViewState(viewState);
            UpdateViewState();
        }

        // PORTED_RVA: 0x485f7f8
        public override void Dispose()
        {
            base.Dispose();
            _cauldronController?.Deactivate();
            _cauldronController = null;
            if (_workbench != null)
            {
                _workbench.Changed -= BuildingChanged;
            }
        }

        // PORTED_RVA: 0x485f8d4
        public StPatrickCauldronStructureController()
        {
        }
    }
}
