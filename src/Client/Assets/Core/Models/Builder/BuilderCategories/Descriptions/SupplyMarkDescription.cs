// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SupplyMarkDescription : Description.Description
    {
        private readonly IDictionary<string, SubsectionSupplyMarkDescription> _subsectionSupplyMarks;

        // PORTED_RVA: 0x5f36e34
        public SupplyMarkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _subsectionSupplyMarks = new Dictionary<string, SubsectionSupplyMarkDescription>();
            foreach (KeyValuePair<string, object> kvp in descrNode)
            {
                _subsectionSupplyMarks.Add(kvp.Key, new SubsectionSupplyMarkDescription(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }
            if (!_subsectionSupplyMarks.ContainsKey("default"))
            {
                _subsectionSupplyMarks.Add("default", new SubsectionSupplyMarkDescription("default", EmptyRaw.Default));
            }
        }

        // PORTED_RVA: 0x5f37450
        public SupplyMarkType CalcSupplyMark(string supplyId, string subsectionId)
        {
            SubsectionSupplyMarkDescription subsection = _subsectionSupplyMarks.ContainsKey(subsectionId)
                ? _subsectionSupplyMarks[subsectionId]
                : _subsectionSupplyMarks["default"];
            return subsection.CalcSupplyMarkType(supplyId);
        }

        // PORTED_RVA: 0x5f375e0
        public bool HasSupply(SupplyMarkType supplyType, string subsectionId)
        {
            SubsectionSupplyMarkDescription subsection = _subsectionSupplyMarks.ContainsKey(subsectionId)
                ? _subsectionSupplyMarks[subsectionId]
                : _subsectionSupplyMarks["default"];
            return subsection.HasSupply(supplyType);
        }
    }
}
