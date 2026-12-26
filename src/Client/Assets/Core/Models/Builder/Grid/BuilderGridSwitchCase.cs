// PORTED_CLASS: Assets.Core.Models.Builder.Grid.BuilderGridSwitchCase
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Builder.Grid
{
    public class BuilderGridSwitchCase
    {
        // PORTED_RVA: 0x5ed6cb8
        public IRequirement Requirement { get; }
        // PORTED_RVA: 0x5ed6cc0
        public IBuilderGridDescription Grid { get; }

        // PORTED_RVA: 0x5ed6cc8
        public BuilderGridSwitchCase(IDictionary<string, object> descrNode)
        {
            Requirement = FactoryManager.Factory.Build<IRequirement>(descrNode.TryGetNode("requirement"));
            IDictionary<string, object> gridNode = descrNode.TryGetNode("grid");
            Grid = FactoryManager.Factory.Build<IBuilderGridDescription>(gridNode.GetString("type", string.Empty), string.Empty, gridNode);
        }
    }
}
