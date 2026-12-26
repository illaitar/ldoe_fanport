// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.TagsCategorySubsection
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building.Views;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class TagsCategorySubsection : BaseCategorySubsectionDescription
    {
        private readonly HashSet<string> _filterTags;

        // PORTED_RVA: 0x5f37f00
        public TagsCategorySubsection(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _filterTags = new HashSet<string>(descrNode.GetStringList("filter_tags"));
        }

        // PORTED_RVA: 0x5f38020
        public override bool CheckItemAdd(StructureView structure)
        {
            return structure.Tags.Overlaps(_filterTags);
        }
    }
}
