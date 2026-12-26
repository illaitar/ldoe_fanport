// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetStorageDialogDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class EquipmentSetStorageDialogDescription
    {
        // PORTED_RVA: 0x50ea798
        // PORTED_RVA: 0x50ea7a0
        public string DefaultBestSetTerm { get; private set; }

        // PORTED_RVA: 0x50ea7a8
        // PORTED_RVA: 0x50ea7b0
        public Dictionary<string, string> CategoryDefaultTagImages { get; private set; }

        // PORTED_RVA: 0x50ea7b8
        // PORTED_RVA: 0x50ea7c0
        public string DefaultStatTitleTerm { get; private set; }

        // PORTED_RVA: 0x50ea7c8
        // PORTED_RVA: 0x50ea7d0
        public string DressStatTitleTerm { get; private set; }

        // PORTED_RVA: 0x50ea7d8
        // PORTED_RVA: 0x50ea7e0
        public string UndressStatTitleTerm { get; private set; }

        // PORTED_RVA: 0x50ea7e8
        // PORTED_RVA: 0x50ea7f0
        public List<string> Stats { get; private set; }

        // PORTED_RVA: 0x50ea7f8
        public EquipmentSetStorageDialogDescription(IDictionary<string, object> descrNode)
        {
            DefaultBestSetTerm = descrNode.GetString("default_best_set_term");
            CategoryDefaultTagImages = descrNode.GetDictionaryStringString("category_default_tag_images");
            DefaultStatTitleTerm = descrNode.GetString("default_stat_title_term");
            DressStatTitleTerm = descrNode.GetString("dress_stat_title_term");
            UndressStatTitleTerm = descrNode.GetString("undress_stat_title_term");
            Stats = descrNode.GetStringList("stats");
        }
    }
}
