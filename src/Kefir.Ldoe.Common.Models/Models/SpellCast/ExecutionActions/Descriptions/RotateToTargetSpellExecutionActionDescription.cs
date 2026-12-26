// PORTED_CLASS: Models.SpellCast.ExecutionActions.Descriptions.RotateToTargetSpellExecutionActionDescription
using Framework.Legacy.Core.DescriptionReader;

namespace Models.SpellCast.ExecutionActions.Descriptions
{
    public class RotateToTargetSpellExecutionActionDescription : BaseSpellExecutionActionDescription
    {
        private readonly long Delay;
        private readonly long Duration;
        private readonly float Speed;
        private readonly float MaxAngle;

        // PORTED_RVA: 0x8ae8104
        public RotateToTargetSpellExecutionActionDescription(IDescriptionReader reader)
            : base(reader)
        {
            Delay = reader.TryGetNode("delay").AsLong(0L);
            Duration = reader.TryGetNode("duration").AsLong(0L);
            Speed = reader.TryGetNode("speed").AsFloat(0f);
            MaxAngle = reader.TryGetNode("max_angle").AsFloat(0f);
        }
    }
}
