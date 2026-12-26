// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.HordeGlobalMapEventDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class HordeGlobalMapEventDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
    {
        // PORTED_RVA: 0x484b130
        public double MoveTime { get; }

        // PORTED_RVA: 0x484b138
        public HordeGlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MoveTime = descrNode.GetDouble("move_time", 0.0);
        }

        // PORTED_RVA: 0x484b1b4
        public override double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId)
        {
            return MoveTime;
        }
    }
}
