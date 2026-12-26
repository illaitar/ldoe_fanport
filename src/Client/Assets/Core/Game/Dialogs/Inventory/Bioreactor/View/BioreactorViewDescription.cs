// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Tuple;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor.View
{
    public sealed class BioreactorViewDescription : Description
    {
        public readonly IDictionary<int, BioreactorUpgradeDescription> UpgradeDescriptions;
        public readonly List<CustomTuple<string, int>> InfoItemsView;
        public readonly IReward StackDroppedReward;
        public readonly string BioreactorEnergyResource;
        public readonly string BioreactorLevelResource;
        public readonly string RequiredItemTag;
        public readonly string AddEnergySound;
        public readonly string FullItemSound;
        public readonly string HeaderLevelTerm;
        public readonly string HeaderNameTerm;
        public readonly string HeaderDescriptionTerm;
        public readonly string InfoPanelDescriptionTerm;
        private readonly IDictionary<string, BioreactorCategoryViewDescription> _recyclingCategories;

        // PORTED_RVA: 0x515f638
        public BioreactorViewDescription(IDictionary<string, object> descrNode)
            : base("bioreactor_view_description", descrNode)
        {
            UpgradeDescriptions = new Dictionary<int, BioreactorUpgradeDescription>();
            InfoItemsView = new List<CustomTuple<string, int>>();

            RequiredItemTag = descrNode.GetString("required_item_tag", string.Empty);
            BioreactorEnergyResource = descrNode.GetString("bioreactor_energy_resource", string.Empty);
            BioreactorLevelResource = descrNode.GetString("bioreactor_level_resource", string.Empty);
            AddEnergySound = descrNode.GetString("add_energy_sound", string.Empty);
            FullItemSound = descrNode.GetString("full_item_sound", string.Empty);
            HeaderLevelTerm = descrNode.GetString("header_level_term", string.Empty);
            HeaderNameTerm = descrNode.GetString("header_name_term", string.Empty);
            HeaderDescriptionTerm = descrNode.GetString("header_description_term", string.Empty);
            InfoPanelDescriptionTerm = descrNode.GetString("info_panel_description_term", string.Empty);
            StackDroppedReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("stack_drop_reward"));

            foreach (object obj in descrNode.GetObjectList("info_items_list"))
            {
                IList<object> item = obj as IList<object>;
                InfoItemsView.Add(new CustomTuple<string, int>(item.GetString(0, string.Empty), item.GetInt(1, 0)));
            }

            IDictionary<string, object> upgradeNodes = descrNode.TryGetNode("level_upgrade_descriptions");
            foreach (string key in upgradeNodes.Keys)
            {
                UpgradeDescriptions.Add(Convert.ToInt32(key), new BioreactorUpgradeDescription(upgradeNodes.TryGetNode(key)));
            }

            _recyclingCategories = BuildDictionaryDescription<BioreactorCategoryViewDescription>(descrNode.GetNode("item_categories"));
        }

        // PORTED_RVA: 0x515ccc8
        public BioreactorCategoryViewDescription GetCategory(IEnumerable<string> tags)
        {
            return _recyclingCategories.Values.Where(recyclingCategory => recyclingCategory.Contains(tags)).FirstOrDefault();
        }
    }
}
