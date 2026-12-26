// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.LocationQuestsCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.QuestsNew.View
{
    public class LocationQuestsCalculator : QuestsCalculatorBase
    {
        // PORTED_RVA: 0x5c6b6cc
        public override bool IsAppropriate(IQuestInfo questInfo, GameManager manager)
        {
            if (questInfo.QuestState != QuestNodeState.InProcess)
            {
                return false;
            }

            QuestViewDisplayOptions options = questInfo.Description.DisplayOptions;
            bool showPaused = (options & QuestViewDisplayOptions.ShowPausedTasks) != 0;
            if ((options & QuestViewDisplayOptions.ShowOnAllLocations) != 0)
            {
                if (showPaused)
                {
                    return true;
                }
                return questInfo.GetActiveTasksInfo().Any(task => task.State == TaskState.InProcess);
            }

            string currentLocationId = manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id;
            return questInfo.GetActiveTasksInfo().Any(task =>
                task.Description.Locations.Contains(currentLocationId) &&
                (showPaused || task.State == TaskState.InProcess));
        }

        // PORTED_RVA: 0x5c6bac0
        public LocationQuestsCalculator()
        {
        }
    }
}
