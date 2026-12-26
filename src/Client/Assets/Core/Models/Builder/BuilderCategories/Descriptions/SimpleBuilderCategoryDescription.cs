// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SimpleBuilderCategoryDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public sealed class SimpleBuilderCategoryDescription : BaseBuilderCategoryDescription
    {
        private readonly HashSet<string> _buildings;

        // PORTED_RVA: 0x5f36274
        public string TabPrefabAddressables { get; }
        // PORTED_RVA: 0x5f3627c
        public override string BuilderItemCachedObjectName { get; }
        // PORTED_RVA: 0x5f36284
        public override EmptyBuilderItemsPlaceholderDescription PlaceholderDescription { get; }
        // PORTED_RVA: 0x5f3628c
        public override bool TurnOffScrollIfBuilderItemsFit { get; }
        // PORTED_RVA: 0x5f36294
        public IEnumerable<string> Buildings => _buildings;
        // PORTED_RVA: 0x5f3629c
        public override IRequirement VisibleRequirement { get; }
        // PORTED_RVA: 0x5f362a4
        public override IRequirement AvailableRequirement { get; }
        // PORTED_RVA: 0x5f362ac
        public override string TabLabel { get; }
        // PORTED_RVA: 0x5f362b4
        public override string TabIcon { get; }
        // PORTED_RVA: 0x5f362bc
        public override bool IsHideRoofButtonShown { get; }
        // PORTED_RVA: 0x5f362c4
        public override InfoPanelDescription InfoPanelDescription { get; }
        // PORTED_RVA: 0x5f362cc
        public override string DeleteLabel { get; }
        // PORTED_RVA: 0x5f362d4
        public override IList<ICategorySubsectionDescription> Subsections { get; }
        // PORTED_RVA: 0x5f362dc
        public override ShopButtonDescription ShopButtonDescription { get; }
        // PORTED_RVA: 0x5f362e4
        public SelectableRulesDescriptionDescription SelectableRules { get; }
        // PORTED_RVA: 0x5f362ec
        public SupplyMarkDescription SupplyMarkRules { get; }

        // PORTED_RVA: 0x5f362f4
        public SimpleBuilderCategoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TabPrefabAddressables = descrNode.GetString("tab_prefab_addressables", string.Empty);
            BuilderItemCachedObjectName = descrNode.GetString("builder_item_cached_object_name", string.Empty);
            PlaceholderDescription = new EmptyBuilderItemsPlaceholderDescription(descrNode.TryGetNode("empty_builder_items_placeholder"));
            TurnOffScrollIfBuilderItemsFit = descrNode.GetBool("turn_off_scroll_if_builder_items_fit", false);
            _buildings = descrNode.GetHashSetString("buildings");
            IDictionary<string, object> visibleRequirementNode = descrNode.TryGetNode("visible_requirement");
            VisibleRequirement = FactoryManager.Factory.Build<IRequirement>(visibleRequirementNode.GetString("type", string.Empty), visibleRequirementNode);
            IDictionary<string, object> availableRequirementNode = descrNode.TryGetNode("available_requirement");
            AvailableRequirement = FactoryManager.Factory.Build<IRequirement>(availableRequirementNode.GetString("type", string.Empty), availableRequirementNode);
            TabLabel = descrNode.GetString("tab_label", string.Empty);
            TabIcon = descrNode.GetString("tab_icon", string.Empty);
            IsHideRoofButtonShown = descrNode.GetBool("is_hide_roof_button_shown", true);
            InfoPanelDescription = new InfoPanelDescription(string.Empty, descrNode.TryGetNode("info_panel"));
            DeleteLabel = descrNode.GetString("delete_label", string.Empty);
            ShopButtonDescription = new ShopButtonDescription(string.Empty, descrNode.TryGetNode("shop_button"));
            SelectableRules = new SelectableRulesDescriptionDescription(string.Empty, descrNode.TryGetNode("selectable_rules"));
            SupplyMarkRules = new SupplyMarkDescription(string.Empty, descrNode.TryGetNode("supply_marks_rules"));
            IList<IDictionary<string, object>> subsectionsNodes = descrNode.GetNodeList("subsections");
            Subsections = new List<ICategorySubsectionDescription>(subsectionsNodes.Count);
            foreach (IDictionary<string, object> subsectionNode in subsectionsNodes)
            {
                Subsections.Add(FactoryManager.Factory.Build<ICategorySubsectionDescription>(subsectionNode.GetString("type", string.Empty), subsectionNode));
            }
        }

        // PORTED_RVA: 0x5f373d0
        public override bool ContainsBuilding(string buildingId)
        {
            return _buildings.Contains(buildingId);
        }

        // PORTED_RVA: 0x5f37428
        public override SelectableType CalcSelectableType(string subsectionId = "default", string buildingType = "default", string objectID = "")
        {
            return SelectableRules.CalcSelectableRule(subsectionId, buildingType, objectID);
        }

        // PORTED_RVA: 0x5f3743c
        public override SupplyMarkType CalcSupplyMark(string supplyId, string subsectionId)
        {
            return SupplyMarkRules.CalcSupplyMark(supplyId, subsectionId);
        }

        // PORTED_RVA: 0x5f375cc
        public override bool HasSupply(SupplyMarkType supplyType, string subsectionId)
        {
            return SupplyMarkRules.HasSupply(supplyType, subsectionId);
        }
    }
}
