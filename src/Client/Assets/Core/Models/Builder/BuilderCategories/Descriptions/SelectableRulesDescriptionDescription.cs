// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableRulesDescriptionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SelectableRulesDescriptionDescription : Description.Description
    {
        // PORTED_RVA: 0x5f350c8
        private IDictionary<string, SubsectionSelectableRulesDescription> _rules { get; }

        // PORTED_RVA: 0x5f350d0
        public SelectableRulesDescriptionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _rules = new Descriptions<SubsectionSelectableRulesDescription>(descrNode.Count);
            foreach (KeyValuePair<string, object> kvp in descrNode)
            {
                _rules.Add(kvp.Key, new SubsectionSelectableRulesDescription(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }
        }

        // PORTED_RVA: 0x5f35c84
        public SelectableType CalcSelectableRule(string subsectionId = "default", string buildingType = "default", string ObjectID = "")
        {
            SubsectionSelectableRulesDescription subsection = _rules.ContainsKey(subsectionId) ? _rules[subsectionId] : _rules["default"];
            return subsection.CalcSelectableType(buildingType, ObjectID);
        }
    }
}
