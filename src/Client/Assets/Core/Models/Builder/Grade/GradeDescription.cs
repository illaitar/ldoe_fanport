// PORTED_CLASS: Assets.Core.Models.Builder.Grade.GradeDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Grade
{
    public class GradeDescription : BuildingDescription, IGradeDescription, IBuildingDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5ed94cc
        public IPrice InstantBuildPrice { get; }
        // PORTED_RVA: 0x5ed94d4
        public int FoundationLevelRequirement { get; }

        // PORTED_RVA: 0x5ed93cc
        public GradeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FoundationLevelRequirement = descrNode.GetInt("foundation_level_requirement", 0);
            IDictionary<string, object> buildPriceNode = descrNode.GetNode("build_price");
            InstantBuildPrice = Description.Description.BuildTypedDescription<IPrice>(descrNode.TryGetNode("instant_build_price", buildPriceNode));
        }
    }
}
