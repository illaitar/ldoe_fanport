// PORTED_CLASS: Assets.Core.Game.Shop.Views.ShopViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Preinitialized;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Sections;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Shop.Views
{
    public class ShopViewDescription : TypedDescription
    {
        protected readonly string _dialogId;

        // PORTED_RVA: 0x488e664
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x488e66c
        public IReward OpenReward { get; }

        // PORTED_RVA: 0x488e674
        public Dictionary<string, ShopCategoryViewDescription> CategoriesViewDescriptions { get; }

        // PORTED_RVA: 0x488e67c
        public string MoneyCategoryId { get; }

        // PORTED_RVA: 0x488e684
        public List<ShopCategoryViewDescription> CategoriesByOrder { get; }

        // PORTED_RVA: 0x488e68c
        public Dictionary<string, ShopSectionViewDescription> Sections { get; }

        // PORTED_RVA: 0x488e694
        public Dictionary<string, ShopSpecialPackViewDescription> SpecialPacksViewDescriptions { get; }

        // PORTED_RVA: 0x488e69c
        public float CategorySpacing { get; }

        // PORTED_RVA: 0x488e6a4
        public float CategoryScrollScreenOffset { get; }

        // PORTED_RVA: 0x488e6ac
        public float ScrollDuration { get; }

        // PORTED_RVA: 0x488e6b4
        public float RemovePackShiftDuration { get; }

        // PORTED_RVA: 0x488e6bc
        public float RemovePackFadeOutDuration { get; }

        // PORTED_RVA: 0x488e6c4
        public string[] PacksCanRemovedAfterBuy { get; }

        // PORTED_RVA: 0x488e6cc
        public string[] AvailableModelsLogics { get; }

        // PORTED_RVA: 0x488e6d4
        public string NewItemNotificationKey { get; }

        // PORTED_RVA: 0x488e6dc
        public ShopBannersViewDescription Banners { get; }

        // PORTED_RVA: 0x488e6e4
        public bool NativeSizeInboxItems { get; }

        // PORTED_RVA: 0x488e6ec
        public ShopVipViewDescription VipViewDescription { get; }

        // PORTED_RVA: 0x488c4d8
        public ShopViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            OpenReward = BuildTypedDescription<IReward>(descrNode.GetNode("open_reward"));
            _dialogId = descrNode.GetString("dialog_id", string.Empty);
            MoneyCategoryId = descrNode.GetString("money_category_id", string.Empty);
            CategoriesViewDescriptions = BuildDictionaryDescription<ShopCategoryViewDescription>(descrNode.GetNode("categories"));
            CategoriesByOrder = new List<ShopCategoryViewDescription>();
            Sections = BuildTypedDictionaryDescription<ShopSectionViewDescription>(descrNode.GetNode("sections"));
            foreach (KeyValuePair<string, ShopCategoryViewDescription> pair in CategoriesViewDescriptions)
            {
                CategoriesByOrder.Add(pair.Value);
            }

            if (CategoriesByOrder.Count > 0)
            {
                CategoriesByOrder.Sort((current, other) => current.Order - other.Order);
            }

            SpecialPacksViewDescriptions = BuildDictionaryDescription<ShopSpecialPackViewDescription>(descrNode.TryGetNode("special_packs"));
            CategorySpacing = descrNode.GetFloat("category_spacing", 0f);
            CategoryScrollScreenOffset = descrNode.GetFloat("category_scroll_screen_offset", 0f);
            ScrollDuration = descrNode.GetFloat("scroll_duration", 0f);
            RemovePackShiftDuration = descrNode.GetFloat("remove_pack_shift_duration", 0f);
            RemovePackFadeOutDuration = descrNode.GetFloat("remove_pack_fade_out", 0f);
            PacksCanRemovedAfterBuy = descrNode.GetStringList("packs_can_removed_after_buy").ToArray();
            AvailableModelsLogics = descrNode.GetStringList("available_models_logics").ToArray();
            Banners = new ShopBannersViewDescription(descrNode.TryGetNode("banners"));
            NativeSizeInboxItems = descrNode.GetBool("native_size_inbox_items", true);
            NewItemNotificationKey = descrNode.GetString("new_item_notification_key", string.Empty);
            if (descrNode.ContainsKey("vip"))
            {
                VipViewDescription = new ShopVipViewDescription("vip", descrNode.TryGetNode("vip"));
            }
        }

        // PORTED_RVA: 0x488f06c
        public virtual IPreinitializedDialogController CreateShopDialogController(GameManager manager, RectTransform canvasTransform)
        {
            return new ShopDialogController(manager, _dialogId, canvasTransform);
        }

        // PORTED_RVA: 0x488f0e0
        public bool StoreHaveNewPackNotification(GameManager manager)
        {
            if (!string.IsNullOrEmpty(NewItemNotificationKey) && LdoePlayerPrefs.HasKey(NewItemNotificationKey))
            {
                return true;
            }

            foreach (ShopCategoryViewDescription category in CategoriesByOrder)
            {
                if (!string.IsNullOrEmpty(category.NewItemNotificationKey)
                    && LdoePlayerPrefs.HasKey(category.NewItemNotificationKey)
                    && category.Requirement.Check(manager.Player, null))
                {
                    return true;
                }
            }

            return LdoePlayerPrefs.GetInt("new_item_notification_key", 0) > 0;
        }

        // PORTED_RVA: 0x488f3bc
        public bool StoreHaveAdPackNotification(GameManager manager)
        {
            foreach (ShopCategoryViewDescription category in CategoriesByOrder)
            {
                if (category.Requirement.Check(manager.Player, null)
                    && category.Stickers.Any(sticker => sticker.State == 5 && sticker.Requirement.Check(manager.Player, null)))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x488f6b0
        public bool StoreHaveFreePackNotification(GameManager manager)
        {
            if (!manager.References.Requirements["ads_bonuses_premium"].Requirement.Check(manager.Player, manager.Player.Context.Arguments))
            {
                return false;
            }

            return manager.ModelView.AdsModelView.GetRemainingImpressions(manager.EntityContext, "revive").Item1 > 0;
        }
    }
}
