// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ProducerTaskCompletedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ProducerTaskCompletedRequirement : Requirement
    {
        private readonly string _producerId;
        private readonly string _taskId;

        // PORTED_RVA: 0x4780b2c
        public string ProducerId => _producerId;

        // PORTED_RVA: 0x4780b34
        public ProducerTaskCompletedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _producerId = descrNode.GetString("producer", "");
            _taskId = descrNode.GetString("task", "");
        }

        // PORTED_RVA: 0x4780c1c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            foreach (Producer producer in entity.Context.ProducerManager.GetRunningProducers(_producerId))
            {
                if (IsSatisfiedByInstance(producer))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4780d30
        public bool IsSatisfiedByInstance(Producer producer)
        {
            if (producer == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(_taskId))
            {
                return producer.State == ProducerState.Completed;
            }
            IReadOnlyList<ProducerTask> tasks = producer.Tasks;
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Description.Id == _taskId)
                {
                    return tasks[i].TaskState == ProducerTaskState.Completed;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4780f9c
        public bool IsSatisfiedBySnapshot(ProducerFinalSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(_taskId))
            {
                return snapshot.State == ProducerState.Completed;
            }
            IReadOnlyList<ProducerTaskSnapshot> tasks = snapshot.Tasks;
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Id == _taskId && tasks[i].State == ProducerTaskState.Completed)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
