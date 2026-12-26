// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.RecruitmentBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class RecruitmentBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _settlersComponentId;
        private readonly string _workerBuildingsComponentId;
        private readonly string _settlerWorkersComponentId;
        private readonly string _recruitmentViewComponentId;

        // PORTED_RVA: 0x5d465d4
        public RecruitmentBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _settlersComponentId = descrNode.GetString("cid_settlers", string.Empty);
            _settlerWorkersComponentId = descrNode.GetString("cid_settler_workers", string.Empty);
            _workerBuildingsComponentId = descrNode.GetString("cid_worker_buildings", string.Empty);
            _recruitmentViewComponentId = descrNode.GetString("vcid_recruitment", string.Empty);
        }

        // PORTED_RVA: 0x5d46724
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _settlersComponentId;
            yield return _workerBuildingsComponentId;
            yield return _settlerWorkersComponentId;
        }

        // PORTED_RVA: 0x5d467d8
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d46824
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _recruitmentViewComponentId;
        }

        // PORTED_RVA: 0x5d468d8
        public SettlersLocationComponent GetSettlersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersLocationComponent>(_settlersComponentId);
        }

        // PORTED_RVA: 0x5d46930
        public SettlersWorkersLocationComponent GetSettlersWorkersLocationComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersWorkersLocationComponent>(_settlerWorkersComponentId);
        }

        // PORTED_RVA: 0x5d46988
        public WorkerBuildingsLocationComponent GetWorkerBuildingsLocationComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<WorkerBuildingsLocationComponent>(_workerBuildingsComponentId);
        }

        // PORTED_RVA: 0x5d469e0
        public RecruitmentLocationViewComponent GetRecruitmentLocationViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<RecruitmentLocationViewComponent>(_recruitmentViewComponentId);
        }

        // PORTED_RVA: 0x5d46a38
        public void FillRecruitmentViewComponent(LocationModel location, SettlersLocationComponent settlersComponent, WorkerBuildingsLocationComponent workerBuildingsComponent, RecruitmentLocationViewComponent recruitments)
        {
            foreach (SettlersItem settler in settlersComponent.SettlersCollection)
            {
                recruitments.AddSettler(settler);
            }

            var furnitures = location.BuilderModel.Furnitures;
            foreach (string buildingGuid in workerBuildingsComponent.Buildings)
            {
                recruitments.AddWorkerBuilding(furnitures[buildingGuid]);
            }
        }

        // PORTED_RVA: 0x5d47050
        public void DisposeRecruits(RecruitmentLocationViewComponent recruitmentLocationViewComponent)
        {
            recruitmentLocationViewComponent.Clear();
        }

        // PORTED_RVA: 0x5d47068
        public void DistributeAllRecruits(References references, RecruitmentLocationViewComponent recruits, SettlersWorkersLocationComponent workers)
        {
            SettlerJobs.SettlerJobs settlerJobs = references.SettlerJobs;
            while (recruits.HasRecruits)
            {
                RecruitItem recruit = recruits.GetRecruit();
                string jobId = settlerJobs.GetJobId(recruit.JobBuilding.Description.Id);
                workers.AddWorker(recruit.Settler.Uid, recruit.JobBuilding.Guid, jobId);
            }
        }

        // PORTED_RVA: 0x5d47284
        public void OnSettlerAdded(RecruitmentLocationViewComponent recruits, SettlersItem settler)
        {
            recruits.AddSettler(settler);
        }

        // PORTED_RVA: 0x5d472a0
        public void OnSettlerRemoved(RecruitmentLocationViewComponent recruits, SettlersItem settler)
        {
            recruits.RemoveSettler(settler);
        }

        // PORTED_RVA: 0x5d472bc
        public void OnAddFurniture(References references, RecruitmentLocationViewComponent recruits, IFurnitureBuilding building)
        {
            if (references.SettlerJobs.IsJobBuilding(building))
            {
                recruits.AddWorkerBuilding(building);
            }
        }

        // PORTED_RVA: 0x5d47314
        public void OnRemoveFurniture(References references, RecruitmentLocationViewComponent recruits, IFurnitureBuilding building)
        {
            if (references.SettlerJobs.IsJobBuilding(building))
            {
                recruits.RemoveWorkerBuilding(building);
            }
        }
    }
}
