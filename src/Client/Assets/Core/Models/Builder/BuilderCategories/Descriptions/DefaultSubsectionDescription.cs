// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.DefaultSubsectionDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building.Views;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class DefaultSubsectionDescription : BaseCategorySubsectionDescription
    {
        // PORTED_RVA: 0x5f335f0
        public DefaultSubsectionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5f34e24
        public override bool CheckItemAdd(StructureView structure)
        {
            return true;
        }
    }
}
