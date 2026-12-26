// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.PipesWaterFlowBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class PipesWaterFlowBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _sourceWaterComponentId;
        private readonly string _pipesWaterFlowComponentId;
        private readonly string _pipesComponentId;
        private readonly string _pipesViewComponentId;

        // PORTED_RVA: 0x5d40ce4
        public PipesWaterFlowBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _sourceWaterComponentId = descrNode.GetString("cid_water_sources", string.Empty);
            _pipesWaterFlowComponentId = descrNode.GetString("cid_pipes_water_flow", string.Empty);
            _pipesComponentId = descrNode.GetString("cid_pipes", string.Empty);
            _pipesViewComponentId = descrNode.GetString("vcid_pipes", string.Empty);
        }

        // PORTED_RVA: 0x5d40e34
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _pipesComponentId;
            yield return _sourceWaterComponentId;
            yield return _pipesWaterFlowComponentId;
        }

        // PORTED_RVA: 0x5d40ee8
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d40f34
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _pipesViewComponentId;
        }

        // PORTED_RVA: 0x5d40fe8
        public PipesLocationViewComponent GetPipesViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipesViewComponentId);
        }

        // PORTED_RVA: 0x5d41040
        public BuildingOccupiedCellsLocationComponent GetWaterSourcesComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuildingOccupiedCellsLocationComponent>(_sourceWaterComponentId);
        }

        // PORTED_RVA: 0x5d41098
        public BuilderPipesLocationComponent GetPipesComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuilderPipesLocationComponent>(_pipesComponentId);
        }

        // PORTED_RVA: 0x5d410f0
        public PipeWaterFlowLocationComponent GetPipesSourcesComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<PipeWaterFlowLocationComponent>(_pipesWaterFlowComponentId);
        }

        // PORTED_RVA: 0x5d41148
        public void OnPipeChanged(PipeWaterFlowLocationComponent pipesWaterFlowComponent, int cellIndex, PipeStatus newStatus)
        {
            if (newStatus != PipeStatus.Exist)
            {
                pipesWaterFlowComponent.Clear(cellIndex);
            }
        }

        // PORTED_RVA: 0x5d41174
        public void UpdateWaterFlow(LocationDescription locationDescription, PipeWaterFlowLocationComponent pipesWaterFlowComponent, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesView, BuildingOccupiedCellsLocationComponent waterSourcesComponent)
        {
            UpdateSources(locationDescription, pipesWaterFlowComponent, pipesComponent, waterSourcesComponent);
            UpdatePipesView(pipesView, pipesComponent, pipesWaterFlowComponent);
        }

        // PORTED_RVA: 0x5d4198c
        private void UpdatePipesView(PipesLocationViewComponent pipesView, BuilderPipesLocationComponent pipesComponent, PipeWaterFlowLocationComponent pipesWaterFlowComponent)
        {
            foreach (int existIndex in pipesComponent.ExistIndexes)
            {
                pipesView.SetPipeConnected(existIndex, pipesWaterFlowComponent.IsSelfSource(existIndex));
            }
        }

        // PORTED_RVA: 0x5d411a8
        private void UpdateSources(LocationDescription locationDescription, PipeWaterFlowLocationComponent pipesWaterFlowComponent, BuilderPipesLocationComponent pipesComponent, BuildingOccupiedCellsLocationComponent waterSourcesComponent)
        {
            List<int> list = new List<int>();
            foreach (int occupiedCell in waterSourcesComponent.OccupiedCells)
            {
                if (pipesComponent.GetPipeStatus(occupiedCell) == PipeStatus.Exist)
                {
                    list.Add(occupiedCell);
                    pipesWaterFlowComponent.SetSourceSide(occupiedCell, true, PipeSourcesBitIndex.SelfSource);
                }
            }

            HashSet<int> visited = new HashSet<int>();
            for (int i = 0; i < list.Count; i++)
            {
                int cellIndex = list[i];
                if (!visited.Contains(cellIndex))
                {
                    visited.Add(cellIndex);
                    foreach (int nearCell in LBViewHelper.GetNearCellsEnum(locationDescription, pipesComponent, cellIndex, PipeStatus.Exist))
                    {
                        PipeSourcesBitIndex waterSourceSide = LBViewHelper.GetWaterSourceSide(locationDescription, nearCell, cellIndex);
                        pipesWaterFlowComponent.SetSourceSide(nearCell, true, waterSourceSide);
                        list.Add(nearCell);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d41c80
        public void OnBuildingRemoved(IEnumerable<int> cells, LocationDescription locationDescription, PipeWaterFlowLocationComponent pipesWaterFlowComponent, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent, BuildingOccupiedCellsLocationComponent waterSourcesComponent)
        {
            foreach (int cell in cells)
            {
                pipesWaterFlowComponent.Clear(cell);
            }
            UpdateSources(locationDescription, pipesWaterFlowComponent, pipesComponent, waterSourcesComponent);
            UpdatePipesView(pipesViewComponent, pipesComponent, pipesWaterFlowComponent);
        }
    }
}
