// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.HordeRootDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class HordeRootDescription
    {
        private List<string> _points;

        // PORTED_RVA: 0x5d371bc
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d371c4
        public List<string> Points => _points;

        // PORTED_RVA: 0x5d371cc
        public HordeRootDescription(IDictionary<string, object> descrNode)
        {
            _points = descrNode.GetStringList("points");
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            string reqType = reqNode.GetString("type", string.Empty);
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqType, reqNode);
        }
    }
}
