// PORTED_CLASS: Models.SpellCast.ExecutionActions.Descriptions.DeathSpellExecutionActionDescription
using Framework.Legacy.Core.DescriptionReader;

namespace Models.SpellCast.ExecutionActions.Descriptions
{
    public class DeathSpellExecutionActionDescription : BaseSpellExecutionActionDescription
    {
        private readonly long _delay;

        // PORTED_RVA: 0x8ae88fc
        public DeathSpellExecutionActionDescription(IDescriptionReader reader)
            : base(reader)
        {
            if (reader.TryGetNode("delay", out IDescriptionReader delayNode))
            {
                _delay = delayNode.AsLong();
            }
        }
    }
}
