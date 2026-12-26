// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.PipeCellSelectorBehaviourViewDescription
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Assets.Core.Manager;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class PipeCellSelectorBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _pipeBuildSelectorComponentId;
        private readonly string _selectorPrefabContainerPath;
        private readonly string _pipesViewComponent;

        // PORTED_RVA: 0x5d20e10
        public PipeCellSelectorBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _pipeBuildSelectorComponentId = descrNode.GetString("vcid_pipe_build_selector", string.Empty);
            _selectorPrefabContainerPath = descrNode.GetString("selector_prefab", string.Empty);
            _pipesViewComponent = descrNode.GetString("vcid_pipes_view", string.Empty);
        }

        // PORTED_RVA: 0x5d20f28
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d20f2c
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _pipeBuildSelectorComponentId;
        }

        // PORTED_RVA: 0x5d20fe0
        public PipeSelectorLocationViewComponent GetSelectorComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeSelectorLocationViewComponent>(_pipeBuildSelectorComponentId);
        }

        // PORTED_RVA: 0x5d21038
        public PipesLocationViewComponent GetPipesViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipesViewComponent);
        }

        // PORTED_RVA: 0x5d21090
        public PipeSelectorContainer CreateSelectorContainer(BattleController battleController)
        {
            PipeSelectorContainer prefab = battleController.Manager.LoadManager.GetLoader(LoaderType.Builder)
                .Get<GameObject>(_selectorPrefabContainerPath)
                .GetComponent<PipeSelectorContainer>();
            return Object.Instantiate(prefab, battleController.BuilderController.CachedTransform, false);
        }

        // PORTED_RVA: 0x5d21190
        public void ChangeEnable(BuilderController builderController, PipeSelectorContainer selectorContainer, PipeSelectorLocationViewComponent selectorViewComponent, PipesLocationViewComponent pipesView)
        {
            if (selectorViewComponent.Enable)
            {
                Vector3 cellPosition = LBViewHelper.GetCellPosition(builderController.LocationModel.Description, selectorViewComponent.CellIndex);
                selectorContainer.CornersAnimatorComponent.Show(cellPosition, pipesView.GetPipeType(selectorViewComponent.CellIndex), pipesView.SupplyId);
            }
            else
            {
                selectorContainer.CornersAnimatorComponent.Hide();
            }
        }

        // PORTED_RVA: 0x5d212a8
        public PipeSelectorContainer DisposeSelectorContainer(PipeSelectorContainer builderContainer)
        {
            Object.Destroy(builderContainer.gameObject);
            return null;
        }
    }
}
