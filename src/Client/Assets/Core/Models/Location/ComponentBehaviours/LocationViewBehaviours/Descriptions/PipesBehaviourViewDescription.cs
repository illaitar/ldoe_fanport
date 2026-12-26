// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.PipesBehaviourViewDescription
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder.BuilderGridHelpers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Assets.Core.Manager;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class PipesBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _pipesViewComponentId;
        private readonly string _pipesContainerAssetPath;

        // PORTED_RVA: 0x5d21d18
        public PipesBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _pipesViewComponentId = descrNode.GetString("vcid_pipes", string.Empty);
            _pipesContainerAssetPath = descrNode.GetString("supply_main_container_prefab", string.Empty);
        }

        // PORTED_RVA: 0x5d21df0
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d21df4
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _pipesViewComponentId;
        }

        // PORTED_RVA: 0x5d21ea8
        public PipesLocationViewComponent GetPipesLocationComponentView(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipesViewComponentId);
        }

        // PORTED_RVA: 0x5d21f00
        public SupplyMainContainer CreatePipesContainer(BattleController battleController, LocationDescription locationDescription, FoundationGridHelper helper, PipesLocationViewComponent component)
        {
            SupplyMainContainer prefab = battleController.Manager.LoadManager.GetLoader(LoaderType.Builder)
                .Get<GameObject>(_pipesContainerAssetPath)
                .GetComponent<SupplyMainContainer>();
            SupplyMainContainer instance = Object.Instantiate(prefab, battleController.BuilderController.transform, false);
            instance.CreateItems(component, helper, locationDescription);
            return instance;
        }

        // PORTED_RVA: 0x5d22310
        public void DrawActualPipes(SupplyMainContainer pipesContainer, LocationDescription locationDescription, FoundationGridHelper helper, PipesLocationViewComponent pipesViewComponent)
        {
            foreach (int existIndex in pipesViewComponent.GetExistIndexes())
            {
                DrawPipeType(pipesContainer, pipesViewComponent, locationDescription, helper, existIndex);
            }
        }

        // PORTED_RVA: 0x5d22664
        public void DrawPipeType(SupplyMainContainer pipesContainer, PipesLocationViewComponent viewComponent, LocationDescription locationDescription, FoundationGridHelper helper, int index)
        {
            SupplyLocationItemContainer itemForIndex = pipesContainer.GetItemForIndex(helper, viewComponent, locationDescription, index);
            itemForIndex.Root.gameObject.SetSafeActive(viewComponent.GetPipeType(index) != PipeType.None);
            DrawDefaultPipe(pipesContainer, viewComponent, index, itemForIndex);
        }

        // PORTED_RVA: 0x5d22820
        private static void DrawDefaultPipe(SupplyMainContainer pipesContainer, PipesLocationViewComponent viewComponent, int index, SupplyLocationItemContainer pipe)
        {
            PipeSettings pipeSettings = pipesContainer.GetPipeSettings(viewComponent, index);
            pipe.MeshFilter.mesh = pipeSettings.Mesh;
            pipe.Root.eulerAngles = Vector3.up * pipeSettings.Rotation;
        }

        // PORTED_RVA: 0x5d22990
        public void ChangeConnected(SupplyMainContainer pipesContainer, PipesLocationViewComponent pipesViewComponent, LocationDescription locationDescription, FoundationGridHelper helper, int index)
        {
        }

        // PORTED_RVA: 0x5d22994
        public void ChangeSelection(BattleController battleController, SupplyMainContainer pipesContainer, PipesLocationViewComponent pipesViewComponent, LocationDescription locationDescription, FoundationGridHelper helper, int index)
        {
            SupplyLocationItemContainer itemForIndex = pipesContainer.GetItemForIndex(helper, pipesViewComponent, locationDescription, index);
            itemForIndex.DrawSelected(1, 2, pipesViewComponent.GetPipeSelected(index));
        }

        // PORTED_RVA: 0x5d22a64
        public void ChangeBroken(SupplyMainContainer pipesContainer, PipesLocationViewComponent pipesViewComponent, LocationDescription locationDescription, FoundationGridHelper helper, int index)
        {
            pipesContainer.GetItemForIndex(helper, pipesViewComponent, locationDescription, index);
            pipesViewComponent.GetPipeBroken(index);
        }

        // PORTED_RVA: 0x5d22ad8
        public void ChangeEnable(SupplyMainContainer pipesContainer, PipesLocationViewComponent pipesViewComponent)
        {
            pipesContainer.Root.SetSafeActive(pipesViewComponent.Enable);
        }

        // PORTED_RVA: 0x5d22b30
        public SupplyMainContainer DisposePipesContainer(SupplyMainContainer container)
        {
            container.DisposeItems();
            Object.Destroy(container.gameObject);
            return null;
        }

        // PORTED_RVA: 0x5d22f88
        public void DisposePipes(PipesLocationViewComponent pipesViewComponent)
        {
            pipesViewComponent.DisposePipesArray();
        }
    }
}
