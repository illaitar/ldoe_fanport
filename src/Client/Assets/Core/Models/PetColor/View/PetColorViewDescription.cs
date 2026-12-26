// PORTED_CLASS: Assets.Core.Models.PetColor.View.PetColorViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PetColor.View
{
    public class PetColorViewDescription : Description.Description
    {
        // PORTED_RVA: 0x5cbb728
        public string Breed { get; }

        // PORTED_RVA: 0x5cbb730
        public int MaterialIndex { get; }

        // PORTED_RVA: 0x5cbb738
        public string DescriptionText { get; }

        // PORTED_RVA: 0x5cbb740
        public string ColorIconId { get; }

        // PORTED_RVA: 0x5cbb748
        public string AdultIconId { get; }

        // PORTED_RVA: 0x5cbb750
        public string PuppyIconId { get; }

        // PORTED_RVA: 0x5cbb758
        public PetColorViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Breed = descrNode.GetString("breed", "common");
            MaterialIndex = descrNode.GetInt("index", 0);
            DescriptionText = descrNode.GetString("description_text", string.Empty);
            ColorIconId = descrNode.GetString("color_icon_id", string.Empty);
            AdultIconId = descrNode.GetString("adult_icon_id", string.Empty);
            PuppyIconId = descrNode.GetString("child_icon_id", string.Empty);
        }
    }
}
