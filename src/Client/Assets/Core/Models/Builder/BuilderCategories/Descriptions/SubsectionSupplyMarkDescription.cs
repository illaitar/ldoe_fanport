// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SubsectionSupplyMarkDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SubsectionSupplyMarkDescription : Description.Description
    {
        private readonly Dictionary<string, SupplyMarkType> _supplyMarks;

        // PORTED_RVA: 0x5f37818
        public SubsectionSupplyMarkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _supplyMarks = new Dictionary<string, SupplyMarkType>();
            foreach (string key in descrNode.Keys)
            {
                _supplyMarks[key] = ConvertStringToMarkType(descrNode.GetString(key, string.Empty));
            }
        }

        // PORTED_RVA: 0x5f37c94
        public SupplyMarkType CalcSupplyMarkType(string supplyId)
        {
            if (_supplyMarks.TryGetValue(supplyId, out SupplyMarkType result))
            {
                return result;
            }
            return SupplyMarkType.None;
        }

        // PORTED_RVA: 0x5f37d10
        public bool HasSupply(SupplyMarkType supplyType)
        {
            return _supplyMarks.ContainsValue(supplyType);
        }

        // PORTED_RVA: 0x5f37c08
        private SupplyMarkType ConvertStringToMarkType(string selectableType)
        {
            if (selectableType == "water")
            {
                return SupplyMarkType.Water;
            }
            if (selectableType == "electricity")
            {
                return SupplyMarkType.Electricity;
            }
            return SupplyMarkType.None;
        }
    }
}
