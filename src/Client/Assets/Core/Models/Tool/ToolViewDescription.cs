// PORTED_CLASS: Assets.Core.Models.Tool.ToolViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Tool
{
    public class ToolViewDescription : global::Assets.Core.Models.Description.Description
    {
        public List<string> SoundGathering { get; }
        public string SoundWork { get; }
        public bool SetTool { get; }
        public string Icon { get; }
        public string PoolId { get; }
        public bool StopActionStanceOnComplete { get; }

        // PORTED_RVA: 0x5b9ca70
        public ToolViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SoundGathering = descrNode.GetStringList("sound_gathering");
            SoundWork = descrNode.GetString("sound_work");
            SetTool = descrNode.GetBool("set_tool", true);
            Icon = descrNode.GetString("icon");
            PoolId = descrNode.GetString("pool_id");
            StopActionStanceOnComplete = descrNode.GetBool("stop_action_stance_on_complete");
        }
    }
}
