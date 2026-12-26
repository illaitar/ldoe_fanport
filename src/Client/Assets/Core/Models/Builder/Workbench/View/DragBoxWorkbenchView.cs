// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.View.DragBoxWorkbenchView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench.View
{
    public class DragBoxWorkbenchView : WorkbenchView
    {
        // PORTED_RVA: 0x5ea9934
        public string StartWorkbenchSound { get; }

        // PORTED_RVA: 0x5ea993c
        public string LoopWorkbenchSound { get; }

        // PORTED_RVA: 0x5ea9944
        public string StopWorkbenchSound { get; }

        // PORTED_RVA: 0x5ea994c
        public DragBoxWorkbenchView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartWorkbenchSound = descrNode.GetString("start_workbench_sound", string.Empty);
            LoopWorkbenchSound = descrNode.GetString("loop_workbench_sound", string.Empty);
            StopWorkbenchSound = descrNode.GetString("stop_workbench_sound", string.Empty);
        }
    }
}
