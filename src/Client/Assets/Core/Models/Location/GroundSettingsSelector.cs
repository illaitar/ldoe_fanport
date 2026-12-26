// PORTED_CLASS: Assets.Core.Models.Location.GroundSettingsSelector
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class GroundSettingsSelector
    {
        private readonly List<GroundSettingsRequirementPair> _groundSettingsVariants;
        private readonly string _default;

        // PORTED_RVA: 0x5cf4084
        public GroundSettingsSelector(IDictionary<string, object> descrNode)
        {
            IList<IDictionary<string, object>> variantsNode = descrNode.GetNodeList("ground_settings_variants");
            _groundSettingsVariants = new List<GroundSettingsRequirementPair>(variantsNode.Count);
            foreach (IDictionary<string, object> variantNode in variantsNode)
            {
                _groundSettingsVariants.Add(new GroundSettingsRequirementPair(variantNode));
            }
            _default = descrNode.GetString("default", string.Empty);
        }

        // PORTED_RVA: 0x5cf4528
        public string CalcGroundSettingsId(IEntity entity, IArguments arguments = default)
        {
            foreach (GroundSettingsRequirementPair variant in _groundSettingsVariants)
            {
                if (variant.Requirement.Check(entity, arguments))
                {
                    return variant.GroundSettingsId;
                }
            }
            return _default;
        }
    }
}
