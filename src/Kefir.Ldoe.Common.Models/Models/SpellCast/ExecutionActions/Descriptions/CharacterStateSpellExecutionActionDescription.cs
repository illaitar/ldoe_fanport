// PORTED_CLASS: Models.SpellCast.ExecutionActions.Descriptions.CharacterStateSpellExecutionActionDescription
using Framework.Legacy.Core.DescriptionReader;

namespace Models.SpellCast.ExecutionActions.Descriptions
{
    public class CharacterStateSpellExecutionActionDescription : BaseSpellExecutionActionDescription
    {
        private readonly string _state;
        private readonly bool _value;
        private readonly long _delay;
        private readonly bool _rollBack;

        // PORTED_RVA: 0x8ae8aa0
        public CharacterStateSpellExecutionActionDescription(IDescriptionReader reader)
            : base(reader)
        {
            _state = reader.GetNode("character_state").AsString();
            _value = reader.GetNode("value").AsBool();
            if (reader.TryGetNode("delay", out IDescriptionReader delayNode))
            {
                _delay = delayNode.AsLong();
            }
            if (reader.TryGetNode("rollback", out IDescriptionReader rollbackNode))
            {
                _rollBack = rollbackNode.AsBool();
            }
        }
    }
}
