// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SubsectionSelectableRulesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SubsectionSelectableRulesDescription : Description.Description
    {
        private readonly IDictionary<string, SelectableType> _selectableTypes;
        private readonly IDictionary<string, SelectableType> _exceptions;

        // PORTED_RVA: 0x5f35570
        public SubsectionSelectableRulesDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _selectableTypes = new Descriptions<SelectableType>();
            foreach (KeyValuePair<string, object> kvp in descrNode)
            {
                if (kvp.Key != "exceptions")
                {
                    _selectableTypes.Add(kvp.Key, ConvertStringToSelectableType(kvp.Value.ToString()));
                }
            }
            _exceptions = new Descriptions<SelectableType>();
            foreach (KeyValuePair<string, object> kvp in descrNode.TryGetNode("exceptions"))
            {
                _exceptions.Add(kvp.Key, ConvertStringToSelectableType(kvp.Value.ToString()));
            }
        }

        // PORTED_RVA: 0x5f35e10
        public SelectableType CalcSelectableType(string type = "default", string ObjectID = "")
        {
            if (_exceptions.ContainsKey(ObjectID))
            {
                return _exceptions[ObjectID];
            }
            if (_selectableTypes.ContainsKey(type))
            {
                return _selectableTypes[type];
            }
            return _selectableTypes["default"];
        }

        // PORTED_RVA: 0x5f3775c
        private SelectableType ConvertStringToSelectableType(string selectableType)
        {
            if (selectableType == "hide")
            {
                return SelectableType.Hide;
            }
            if (selectableType == "transparent")
            {
                return SelectableType.Transparent;
            }
            if (selectableType == "show")
            {
                return SelectableType.Show;
            }
            return SelectableType.Hide;
        }
    }
}
