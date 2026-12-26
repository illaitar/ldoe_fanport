// PORTED_CLASS: Assets.Core.Models.ToolFinder.ToolFinder
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Tool;
using Client.Models.References;

namespace Assets.Core.Models.ToolFinder
{
    public abstract class ToolFinder : IToolFinder, global::Core.Models.Typed.ITyped
    {
        public string Type { get; private set; }
        public abstract string ToolLabel { get; }

        // PORTED_RVA: 0x5b9a8dc
        protected ToolFinder(IDictionary<string, object> descrNode)
        {
        }

        public abstract bool CheckTool(CharacterModel character);
        public abstract ITool GetTool(CharacterModel character);
        public abstract string GetFirstAcceptableToolId(References references, CharacterModel character);
    }
}
