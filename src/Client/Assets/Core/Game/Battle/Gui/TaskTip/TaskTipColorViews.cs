// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipColorViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TaskTipColorViews : DebugDictionary<string, TaskTipColorView>
    {
        // PORTED_RVA: 0x4c98ae8
        public TaskTipColorViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new TaskTipColorView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
