// PORTED_CLASS: Assets.Core.Models.Builder.Building.Views.CollectionView
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Builder.Building.Views
{
    public class CollectionView
    {
        // PORTED_RVA: 0x5ef8658
        public string Id { get; }

        // PORTED_RVA: 0x5ef8660
        public string Name { get; }

        // PORTED_RVA: 0x5ef8668
        public string Description { get; }

        // PORTED_RVA: 0x5ef8670
        public string FinalizeButtonText { get; }

        // PORTED_RVA: 0x5ef8678
        // PORTED_RVA: 0x5ef8680
        public string BuyShopPackButtonText { get; private set; }

        // PORTED_RVA: 0x5ef8688
        public string Sprite { get; }

        // PORTED_RVA: 0x5ef8690
        public string TitleIcon { get; }

        // PORTED_RVA: 0x5ef8698
        public string VideoView { get; }

        // PORTED_RVA: 0x5ef86a0
        public float SpriteSize { get; }

        // PORTED_RVA: 0x5ef86a8
        public bool HideBackground { get; }

        // PORTED_RVA: 0x5ef86b0
        public Dictionary<string, int> Collections { get; }

        // PORTED_RVA: 0x5ef86b8
        public string DialogID { get; }

        // PORTED_RVA: 0x5ef86c0
        public bool AlwaysAvailable { get; }

        // PORTED_RVA: 0x5ef86c8
        public string CompleteNotifyDialogId { get; }

        // PORTED_RVA: 0x5ef86d0
        public string FailNotificationTerm { get; }

        // PORTED_RVA: 0x5ef86d8
        public IRequirement AvailableCollectionRequirement { get; }

        // PORTED_RVA: 0x5ef86e0
        public ILabel AvailableCollectionTerm { get; }

        // PORTED_RVA: 0x5ef86e8
        public CollectionView(string id, IDictionary<string, object> node)
        {
            Id = id;
            Name = node.GetString("name", string.Empty);
            DialogID = node.GetString("dialog_id", string.Empty);
            Description = node.GetString("description", string.Empty);
            FinalizeButtonText = node.GetString("finalize_button_text", string.Empty);
            BuyShopPackButtonText = node.GetString("buy_shop_pack_button_text", string.Empty);
            Sprite = node.GetString("sprite", string.Empty);
            SpriteSize = node.GetFloat("sprite_size", 1f);
            TitleIcon = node.GetString("title_icon", string.Empty);
            HideBackground = node.GetBool("hide_background", false);
            AlwaysAvailable = node.GetBool("always_available", false);
            CompleteNotifyDialogId = node.GetString("complete_notify_dialog_id", string.Empty);
            FailNotificationTerm = node.GetString("fail_notification_term", "sync_error_reload_description");
            VideoView = node.GetString("video_view", string.Empty);
            Collections = new Dictionary<string, int>();
            IDictionary<string, object> collectionsNode = node.TryGetNode("collections");
            foreach (KeyValuePair<string, object> kvp in collectionsNode)
            {
                Collections[kvp.Key] = Convert.ToInt32(kvp.Value);
            }
            IDictionary<string, object> reqNode = node.TryGetNode("available_collection_requirement");
            AvailableCollectionRequirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
            object termVal = node.GetValue("available_collection_term", "new_base_supply_requirement");
            AvailableCollectionTerm = FactoryManager.Factory.Build<ILabel>(termVal);
        }
    }
}
