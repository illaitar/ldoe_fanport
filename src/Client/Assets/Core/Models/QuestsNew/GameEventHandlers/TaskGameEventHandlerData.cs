// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.TaskGameEventHandlerData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public class TaskGameEventHandlerData : IGameEventHandlerData
    {
        // PORTED_RVA: 0x5c7de44
        // PORTED_RVA: 0x5c7de4c
        public string TaskId { get; set; }

        // PORTED_RVA: 0x5c7de54
        // PORTED_RVA: 0x5c7de5c
        public string QuestId { get; set; }

        // PORTED_RVA: 0x5c7de64
        public TaskGameEventHandlerData()
        {
        }
    }
}
