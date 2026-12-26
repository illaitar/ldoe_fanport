// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.PresetGlobalMapEventDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class PresetGlobalMapEventDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
    {
        // PORTED_RVA: 0x484b730
        public int Time { get; }

        // PORTED_RVA: 0x484b738
        public PresetGlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = descrNode.GetInt("time", 0);
            IsPreset = true;
        }

        // PORTED_RVA: 0x484b7bc
        public override double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId)
        {
            return Time;
        }
    }
}
