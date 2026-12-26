// PORTED_CLASS: Assets.Core.Game.Battle.Builder.MultiCatHouseStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Builder
{
    public class MultiCatHouseStructureController : global::Assets.Core.Game.Battle.Builder.MultiWorkbenchStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer _catContainer;
        private global::Assets.Core.Game.Battle.Builder.CatHouseCatsController _catsController;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench> _catWorkbenches = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench>();

        // PORTED_RVA: 0x4c3bf5c
        public MultiCatHouseStructureController()
        {
        }

        // PORTED_RVA: 0x4c3ad98
        protected override void OnInit()
        {
            base.OnInit();
            _catContainer = (global::Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer)Container;
        }

        // PORTED_RVA: 0x4c3afcc
        protected override void OnAttach()
        {
            base.OnAttach();
            foreach (var workbench in MultiWorkbenchFurniture.Workbenches)
            {
                var catWorkbench = (global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench)workbench;
                catWorkbench.CalculateStartPoints();
                _catWorkbenches.Add(catWorkbench);
                catWorkbench.Changed += OnWorkbenchChanged;
            }

            _catsController = new global::Assets.Core.Game.Battle.Builder.CatHouseCatsController(
                Manager,
                BattleController,
                Manager.LocationsManager.Current,
                _catContainer,
                _catWorkbenches);
            _catsController.Activate();
        }

        // PORTED_RVA: 0x4c3b4e0
        private void OnWorkbenchChanged(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            int index = GetIndexByWorkbench(workbench);
            if (index < 0)
            {
                return;
            }

            UpdateState(index, false);
        }

        // PORTED_RVA: 0x4c3b524
        private int GetIndexByWorkbench(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            for (int i = 0; i < _catWorkbenches.Count; i++)
            {
                if (_catWorkbenches[i] == workbench)
                {
                    return i;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x4c3b5c0
        private void UpdateState(int workbenchIndex, bool isInit)
        {
            UpdateBuildingState();
            UpdateCatState(workbenchIndex, isInit);
        }

        // PORTED_RVA: 0x4c3b5f0
        private void UpdateBuildingState()
        {
            if (IsWorking())
            {
                SetFeedState();
            }
            else
            {
                SetDefaultState();
            }
        }

        // PORTED_RVA: 0x4c3b760
        private bool IsWorking()
        {
            return _catWorkbenches.Any(workbench => workbench.Working);
        }

        // PORTED_RVA: 0x4c3b85c
        private void SetFeedState()
        {
            _catContainer.ViewState.State = 1;
        }

        // PORTED_RVA: 0x4c3b888
        private void SetDefaultState()
        {
            _catContainer.ViewState.State = 0;
        }

        // PORTED_RVA: 0x4c3b8b4
        private void UpdateAllCatStates(bool isInit)
        {
            for (int i = 0; i < _catWorkbenches.Count; i++)
            {
                UpdateCatState(i, isInit);
            }
        }

        // PORTED_RVA: 0x4c3b618
        private void UpdateCatState(int workbenchIndex, bool isInit)
        {
            var workbench = _catWorkbenches[workbenchIndex];
            global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates state;
            if (isInit && !workbench.OutputInventories.IsEmpty())
            {
                state = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench;
            }
            else
            {
                state = workbench.Working
                    ? global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Eating
                    : global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Default;
            }

            _catsController.RespawnCatByState(workbenchIndex, state);
        }

        // PORTED_RVA: 0x4c3b928
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            base.OnSetPosition(position);
            _catsController.ClearAllCatsOnStart();
            UpdateBuildingState();
            UpdateAllCatStates(true);
        }

        // PORTED_RVA: 0x4c3b960
        public override void BlueprintViewChanded(bool selectable)
        {
            UpdateBuildingState();
        }

        // PORTED_RVA: 0x4c3b964
        public override void Dispose()
        {
            if (_catsController != null)
            {
                _catsController.Deactivate();
            }

            foreach (var workbench in _catWorkbenches)
            {
                if (workbench != null)
                {
                    workbench.Changed -= OnWorkbenchChanged;
                }
            }

            _catWorkbenches.Clear();
            base.Dispose();
        }
    }
}
