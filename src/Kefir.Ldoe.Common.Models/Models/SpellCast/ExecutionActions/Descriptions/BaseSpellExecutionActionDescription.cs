// PORTED_CLASS: Models.SpellCast.ExecutionActions.Descriptions.BaseSpellExecutionActionDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;

namespace Models.SpellCast.ExecutionActions.Descriptions
{
    public abstract class BaseSpellExecutionActionDescription : Typed, ISpellExecutionActionDescription, ITyped, IIdentified
    {
        private readonly SpellExecutionState ExecutionState;

        // PORTED_RVA: 0x8aeb9a0
        protected BaseSpellExecutionActionDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            ExecutionState = ParseExecutionPlace(reader.TryGetNode("state").AsString());
        }

        // PORTED_RVA: 0x8aebc2c
        private static SpellExecutionState ParseExecutionPlace(string raw)
        {
            if (raw == "precast")
            {
                return SpellExecutionState.PreCast;
            }
            if (raw == "cast")
            {
                return SpellExecutionState.Cast;
            }
            if (raw == "postcast")
            {
                return SpellExecutionState.PostCast;
            }
            if (raw == "interrupted")
            {
                return SpellExecutionState.Interrupted;
            }
            return SpellExecutionState.None;
        }
    }
}
