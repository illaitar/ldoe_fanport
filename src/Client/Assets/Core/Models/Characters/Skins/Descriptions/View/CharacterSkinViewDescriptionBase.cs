// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.CharacterSkinViewDescriptionBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public abstract class CharacterSkinViewDescriptionBase : TypedDescription, ICharacterSkinViewDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e55504
        public string SkinCategory { get; }

        // PORTED_RVA: 0x5e5550c
        public string Icon { get; }

        // PORTED_RVA: 0x5e55514
        public string NotificationSprite { get; }

        public abstract string NotificationMessage { get; }

        // PORTED_RVA: 0x5e5551c
        public int RareNumber { get; }

        // PORTED_RVA: 0x5e55524
        public string NameTerm { get; }

        // PORTED_RVA: 0x5e5552c
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x5e55534
        public string CustomSkinController { get; }

        // PORTED_RVA: 0x5e5553c
        public IDictionary<string, object> CustomSettings { get; }

        // PORTED_RVA: 0x5e55544
        public bool IsCustomBackpack { get; }

        // PORTED_RVA: 0x5e5554c
        public bool AutoNotification { get; }

        // PORTED_RVA: 0x5e55554
        public ICustomSkinPreviewSettings CustomSkinPreviewSettings { get; }

        // PORTED_RVA: 0x5e5555c
        public bool IsPartOfFamily => Family.Count > 0;

        // PORTED_RVA: 0x5e55608
        public IList<string> Family { get; }

        // PORTED_RVA: 0x5e55610
        public bool IsMainInFamily { get; }

        // PORTED_RVA: 0x5e55618
        public string PerkId { get; }

        // PORTED_RVA: 0x5e54a30
        protected CharacterSkinViewDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SkinCategory = descrNode.GetString("skin_category", string.Empty);
            Icon = descrNode.GetString("icon", string.Empty);
            NotificationSprite = descrNode.GetString("notification_sprite", string.Empty);
            RareNumber = descrNode.GetInt("rare_number", 0);
            IsCustomBackpack = descrNode.GetBool("is_custom_backpack", false);
            NameTerm = descrNode.GetString("name_term", string.Empty);
            DescriptionTerm = descrNode.GetString("description_term", string.Empty);
            CustomSkinController = descrNode.GetString("custom_skin_controller", string.Empty);
            CustomSettings = global::Extensions.RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("custom_settings"));
            AutoNotification = descrNode.GetBool("auto_notification", true);
            Family = descrNode.GetStringList("family");
            IsMainInFamily = descrNode.GetBool("is_main_in_family", true);
            PerkId = descrNode.GetString("perk_id", string.Empty);

            IDictionary<string, object> customPreviewNode = CustomSettings.TryGetNode("custom_preview");
            CustomSkinPreviewSettings = customPreviewNode == EmptyRaw.Default
                ? (ICustomSkinPreviewSettings)new EmptyCustomSkinPreviewSettings()
                : new CustomSkinPreviewSettings(customPreviewNode);
        }

        // PORTED_RVA: 0x5e55730
        private void DebugAddressables()
        {
        }

        public abstract Vector3 GetPivot(IInventoryCell bodyPartCell);

        public abstract float GetScale(IInventoryCell bodyPartCell);

        public abstract int GetBodyPart(CharacterModel characterModel, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview = true);

        public abstract bool IsEquipped(CharacterModel characterModel, string partType);

        public abstract int GetBodyPartPreview(int gender, string partType, int defaultBodypart, bool useCustomPreview = true);
    }
}
