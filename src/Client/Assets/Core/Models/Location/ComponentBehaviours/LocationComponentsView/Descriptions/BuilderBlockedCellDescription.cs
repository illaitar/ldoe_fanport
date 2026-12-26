// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.BuilderBlockedCellDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions
{
    public sealed class BuilderBlockedCellDescription
    {
        private readonly HashSet<int> _indexes;
        private readonly bool _include;

        // PORTED_RVA: 0x5d2f660
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d2f668
        public BuilderBlockedCellDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            string reqType = reqNode.GetString("type", string.Empty);
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqType, reqNode);
            _indexes = new HashSet<int>(descrNode.GetIntList("indexes"));
            _include = descrNode.GetBool("include", false);
        }

        // PORTED_RVA: 0x5d2f8b0
        public bool IsBlocked(int cellIndex)
        {
            return _indexes.Contains(cellIndex) != _include;
        }
    }
}
