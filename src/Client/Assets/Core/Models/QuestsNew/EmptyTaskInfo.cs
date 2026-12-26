// PORTED_CLASS: Assets.Core.Models.QuestsNew.EmptyTaskInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Identified;

namespace Assets.Core.Models.QuestsNew
{
    public struct EmptyTaskInfo : ITaskInfo, IIdentified
    {
        // PORTED_RVA: 0x5c4e71c
        public ITaskViewDescription Description { get; }

        // PORTED_RVA: 0x5c4e724
        public TaskState State { get; }

        // PORTED_RVA: 0x5c4e72c
        public string Id { get; }

        // PORTED_RVA: 0x5c4e734
        public int TaskCounter { get; }

        // PORTED_RVA: 0x5c4d638
        public EmptyTaskInfo(ITaskViewDescription taskDescription)
        {
            Description = taskDescription;
            Id = taskDescription.Id;
            TaskCounter = 0;
            State = TaskState.Empty;
        }
    }
}
