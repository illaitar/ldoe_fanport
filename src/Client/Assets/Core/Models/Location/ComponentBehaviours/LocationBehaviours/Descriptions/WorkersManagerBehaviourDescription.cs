// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.WorkersManagerBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.SettlerJobs.Descriptions;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class WorkersManagerBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _settlersComponentId;
        private readonly string _settlerWorkersComponentId;

        // PORTED_RVA: 0x5d4aa68
        public WorkersManagerBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _settlersComponentId = descrNode.GetString("cid_settlers", string.Empty);
            _settlerWorkersComponentId = descrNode.GetString("cid_settler_workers", string.Empty);
        }

        // PORTED_RVA: 0x5d4ab40
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _settlersComponentId;
            yield return _settlerWorkersComponentId;
        }

        // PORTED_RVA: 0x5d4abf4
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d4ac40
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d4ace0
        public SettlersLocationComponent GetSettlersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersLocationComponent>(_settlersComponentId);
        }

        // PORTED_RVA: 0x5d4ad38
        public SettlersWorkersLocationComponent GetSettlersWorkersLocationComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersWorkersLocationComponent>(_settlerWorkersComponentId);
        }

        // PORTED_RVA: 0x5d4ad90
        public void FillExistedJobBehaviours(SimpleBehaviourContext behaviourContext, SettlersWorkersLocationComponent workersComponent, IDictionary<Worker, List<ILocationBehaviourController>> behaviours)
        {
            References references = behaviourContext.BattleController.Manager.References;
            Descriptions<ILocationBehaviourDescription> locationBehaviours = references.LocationBehaviours;
            foreach (Worker worker in workersComponent.WorkersCollection)
            {
                ISettlerJobDescription job = references.SettlerJobs.GetJob(worker.Job);
                WorkerBehaviourViewContext context = new WorkerBehaviourViewContext(behaviourContext.BattleController, worker);
                List<ILocationBehaviourController> list = new List<ILocationBehaviourController>();
                foreach (string behaviourId in job.Behaviours)
                {
                    ILocationBehaviourDescription behaviourDescription = locationBehaviours[behaviourId];
                    ILocationBehaviourController controller = FactoryManager.Factory.Build<ILocationBehaviourController>(behaviourDescription.Type, new object[] { behaviourDescription, context });
                    controller.Init();
                    list.Add(controller);
                }

                if (list.Count > 0)
                {
                    behaviours.Add(worker, list);
                }
            }
        }

        // PORTED_RVA: 0x5d4b7cc
        public void OnWorkerAdded(SimpleBehaviourContext behaviourContext, Worker worker, IDictionary<Worker, List<ILocationBehaviourController>> behaviours)
        {
            References references = behaviourContext.BattleController.Manager.References;
            Descriptions<ILocationBehaviourDescription> locationBehaviours = references.LocationBehaviours;
            ISettlerJobDescription job = references.SettlerJobs.GetJob(worker.Job);
            CreateDynamicComponents(worker, job, locationBehaviours, behaviourContext.BattleController.Location.LocationComponents);
            List<ILocationBehaviourController> list = new List<ILocationBehaviourController>();
            WorkerBehaviourContext context = new WorkerBehaviourContext(behaviourContext.BattleController, worker);
            foreach (string behaviourId in job.Behaviours)
            {
                ILocationBehaviourDescription behaviourDescription = locationBehaviours[behaviourId];
                ILocationBehaviourController controller = FactoryManager.Factory.Build<ILocationBehaviourController>(behaviourDescription.Type, new object[] { behaviourDescription, context });
                controller.Init();
                list.Add(controller);
            }

            if (list.Count > 0)
            {
                behaviours.Add(worker, list);
            }
        }

        // PORTED_RVA: 0x5d4bf48
        private void CreateDynamicComponents(Worker worker, ISettlerJobDescription jobDescription, Descriptions<ILocationBehaviourDescription> behaviourDescriptions, LocationComponentsManager locationComponents)
        {
            foreach (string behaviourId in jobDescription.Behaviours)
            {
                ILocationBehaviourDescription behaviourDescription = behaviourDescriptions[behaviourId];
                foreach (Tuple<string, string> tuple in behaviourDescription.GetDynamicComponentIds(worker.Uid))
                {
                    if (!locationComponents.Contains(tuple.Item2))
                    {
                        locationComponents.AddDynamicComponent<IJobLocationComponent>(tuple.Item1, tuple.Item2, EmptyRaw.Default).SetAttachedWorker(worker.Uid);
                        worker.SetAttachedComponent(tuple.Item1, tuple.Item2);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d4c754
        public void OnWorkerRemoved(SimpleBehaviourContext behaviourContext, Worker worker, IDictionary<Worker, List<ILocationBehaviourController>> behaviours)
        {
            List<ILocationBehaviourController> list = behaviours[worker];
            behaviours.Remove(worker);
            foreach (ILocationBehaviourController controller in list)
            {
                controller.Dispose();
            }

            LocationComponentsManager locationComponents = behaviourContext.BattleController.Location.LocationComponents;
            foreach (string componentKey in worker.Components)
            {
                locationComponents.RemoveDynamicComponent(componentKey);
            }
        }

        // PORTED_RVA: 0x5d4cc8c
        public void DisposeExistedBehaviours(IDictionary<Worker, List<ILocationBehaviourController>> behaviours)
        {
            foreach (List<ILocationBehaviourController> list in behaviours.Values)
            {
                foreach (ILocationBehaviourController controller in list)
                {
                    controller.Dispose();
                }
            }
        }
    }
}
