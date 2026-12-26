// PORTED_CLASS: Assets.Core.Models.ToolFinder.DefaultToolFinder
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Tool;
using Client.Models.References;

namespace Assets.Core.Models.ToolFinder
{
    public class DefaultToolFinder : ToolFinder
    {
        // PORTED_RVA: 0x5b9a894
        public override string ToolLabel => "default";

        // PORTED_RVA: 0x5b9a8d4
        public DefaultToolFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5b9a8e4
        public override bool CheckTool(CharacterModel character)
        {
            return true;
        }

        // PORTED_RVA: 0x5b9a8ec
        public override ITool GetTool(CharacterModel character)
        {
            return new DefaultTool(character.DefaultToolDescription, null);
        }

        // PORTED_RVA: 0x5b9a9b4
        public override string GetFirstAcceptableToolId(References references, CharacterModel character)
        {
            return character.DefaultToolDescription.Id;
        }
    }
}
