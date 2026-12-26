using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.View.Logics;

namespace Client.UI.Common.QuestTaskView
{
    public static class QuestTaskHelper
    {
        public static (bool, int) GetCounterLogicData(ITaskViewDescription taskViewDescription)
        {
            foreach (IQuestTaskViewLogicDescription logic in taskViewDescription.Logics.Values)
            {
                if (logic is TaskCounterViewLogicDescription counterLogic)
                {
                    return (true, counterLogic.MaxCounterValue);
                }
            }
            return (false, 0);
        }
    }
}
