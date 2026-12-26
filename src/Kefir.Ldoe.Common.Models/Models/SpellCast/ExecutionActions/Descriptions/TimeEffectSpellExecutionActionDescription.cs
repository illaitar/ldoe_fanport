// PORTED_CLASS: Models.SpellCast.ExecutionActions.Descriptions.TimeEffectSpellExecutionActionDescription
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.TimeEffect;

namespace Models.SpellCast.ExecutionActions.Descriptions
{
    public class TimeEffectSpellExecutionActionDescription : BaseSpellExecutionActionDescription
    {
        private readonly bool ApplyToSelf;
        private readonly long Delay;
        private readonly ITimeEffectDescription TimeEffectDescription;

        // PORTED_RVA: 0x8ae854c
        public TimeEffectSpellExecutionActionDescription(IDescriptionReader reader)
            : base(reader)
        {
            ApplyToSelf = reader.TryGetNode("apply_to_self").AsBool(false);
            Delay = reader.TryGetNode("delay").AsLong(0L);
            TimeEffectDescription = reader.TryGetNode("time_effect").TryAsItem<ITimeEffectDescription>("time_effects");
        }
    }
}
