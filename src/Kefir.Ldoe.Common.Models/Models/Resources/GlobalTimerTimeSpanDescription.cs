// PORTED_CLASS: Models.Resources.GlobalTimerTimeSpanDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Models.Model.GlobalTimers;

namespace Models.Resources
{
    public sealed class GlobalTimerTimeSpanDescription : Typed, ITimeSpanDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8af5140
        public long BeginTs { get; }

        // PORTED_RVA: 0x8af5148
        public long Period { get; }

        // PORTED_RVA: 0x8ae92c8
        public GlobalTimerTimeSpanDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            IGlobalTimerDescription timer = reader.GetNode("global_timer_id").AsItem<IGlobalTimerDescription>("global_timers");
            BeginTs = (long)timer.BeginTs.TotalMilliseconds;
            Period = (long)timer.Duration.TotalMilliseconds;
        }
    }
}
