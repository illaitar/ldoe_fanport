// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipsViewContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TaskTipsViewContainer : MonoBehaviour
    {
        [SerializeField]
        private TraceTaskTipViewContainer _traceTaskTipViewContainer;
        [SerializeField]
        private ArrowTaskTipViewContainer _arrowTaskTipViewContainer;

        // PORTED_RVA: 0x4c99df8
        public TaskTipViewContainer GetContainer(string type)
        {
            if (type == "trace")
            {
                return _traceTaskTipViewContainer;
            }

            if (type == "arrow")
            {
                return _arrowTaskTipViewContainer;
            }

            return null;
        }

        // PORTED_RVA: 0x4c99e98
        public TaskTipsViewContainer()
        {
        }
    }
}
