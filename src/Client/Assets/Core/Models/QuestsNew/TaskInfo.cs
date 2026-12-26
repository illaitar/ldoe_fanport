// PORTED_CLASS: Assets.Core.Models.QuestsNew.TaskInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.QuestsNew
{
    public struct TaskInfo : ITaskInfo, IIdentified
    {
        // PORTED_RVA: 0x5c5f828
        public ITaskViewDescription Description { get; }

        // PORTED_RVA: 0x5c5f830
        public TaskState State { get; }

        // PORTED_RVA: 0x5c5f838
        public string Id { get; }

        // PORTED_RVA: 0x5c5f840
        public int TaskCounter { get; }

        // PORTED_RVA: 0x5c5f848
        public TaskInfo(ITask task)
        {
            Description = task.Description;
            Id = task.Id;
            TaskCounter = task.TaskCounter;
            State = task.State;
        }
    }
}
