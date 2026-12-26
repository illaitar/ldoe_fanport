// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.BaseBuilderCategoryDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public abstract class BaseBuilderCategoryDescription : TypedDescription, IBuilderCategoryDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5f33530
        public ICategorySubsectionDescription DefaultSubsection { get; }
        public abstract string BuilderItemCachedObjectName { get; }
        public abstract EmptyBuilderItemsPlaceholderDescription PlaceholderDescription { get; }
        public abstract bool TurnOffScrollIfBuilderItemsFit { get; }
        public abstract IRequirement VisibleRequirement { get; }
        public abstract IRequirement AvailableRequirement { get; }
        public abstract string TabLabel { get; }
        public abstract string TabIcon { get; }
        public abstract bool IsHideRoofButtonShown { get; }
        public abstract InfoPanelDescription InfoPanelDescription { get; }
        public abstract string DeleteLabel { get; }
        public abstract IList<ICategorySubsectionDescription> Subsections { get; }
        public abstract ShopButtonDescription ShopButtonDescription { get; }

        public abstract bool ContainsBuilding(string buildingId);
        public abstract SelectableType CalcSelectableType(string subsectionId = "default", string buildingType = "default", string objectID = "");
        public abstract SupplyMarkType CalcSupplyMark(string supplyId, string subsectionId);
        public abstract bool HasSupply(SupplyMarkType supplyType, string subsectionId);

        // PORTED_RVA: 0x5f33538
        protected BaseBuilderCategoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DefaultSubsection = new DefaultSubsectionDescription(descrNode.TryGetNode("default_subsection"));
        }
    }
}
