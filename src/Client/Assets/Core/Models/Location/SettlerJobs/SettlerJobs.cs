// PORTED_CLASS: Assets.Core.Models.Location.SettlerJobs.SettlerJobs
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.Location.SettlerJobs.Descriptions;
using Extensions;

namespace Assets.Core.Models.Location.SettlerJobs
{
    public class SettlerJobs
    {
        private Dictionary<string, string> _buildingsToJobMap;
        private Descriptions<ISettlerJobDescription> _jobs;

        // PORTED_RVA: 0x5d1c9b8
        public SettlerJobs(IDictionary<string, object> descrNode)
        {
            _buildingsToJobMap = descrNode.TryGetDictionary("building_to_job_map");
            _jobs = CreateTypedDescriptions<ISettlerJobDescription>(descrNode.GetNode("jobs"));
        }

        // PORTED_RVA: 0x5d1ca8c
        public string GetJobId(string buildingDescriptionId)
        {
            return _buildingsToJobMap[buildingDescriptionId];
        }

        // PORTED_RVA: 0x5d1cae4
        public ISettlerJobDescription GetJob(string jobId)
        {
            return _jobs[jobId];
        }

        // PORTED_RVA: 0x5d1cb3c
        public bool IsJobBuilding(IBuilding building)
        {
            return _buildingsToJobMap.ContainsKey(building.Description.Id);
        }

        // PORTED_RVA: 0x684e2cc
        private Descriptions<T> CreateTypedDescriptions<T>(IDictionary<string, object> descrNode) where T : IDescription
        {
            Descriptions<T> result = new Descriptions<T>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                result.Add(key, FactoryManager.Factory.Build<T>(node.GetString("type", string.Empty), key, node));
            }
            return result;
        }
    }
}
