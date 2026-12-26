// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.InventoryModels.InventoryStack.View
{
    public class InventoryStackView
    {
        private const string _descriptionKey = "description";

        // PORTED_RVA: 0x5da848c
        public ILabel UseBehaviourButtonTextLabel { get; }

        // PORTED_RVA: 0x5da8494
        public string Id { get; }

        // PORTED_RVA: 0x5da849c
        public string Sprite { get; }

        // PORTED_RVA: 0x5da84a4
        public string VideoView { get; }

        // PORTED_RVA: 0x5da84ac
        public string Name { get; }

        // PORTED_RVA: 0x5da84b4
        public string Description { get; }

        // PORTED_RVA: 0x5da84bc
        public List<string> Descriptions { get; }

        // PORTED_RVA: 0x5da84c4
        public ILabel DescriptionLabel { get; }

        // PORTED_RVA: 0x5da84cc
        public bool HasDescriptionLabel { get; }

        // PORTED_RVA: 0x5da84d4
        public string FullDescription { get; }

        // PORTED_RVA: 0x5da84dc
        public int Bodypart { get; }

        // PORTED_RVA: 0x5da84e4
        public bool IsHeadMask { get; }

        // PORTED_RVA: 0x5da84ec
        public bool IsBuilderItem { get; }

        // PORTED_RVA: 0x5da84f4
        public string SoundUse { get; }

        // PORTED_RVA: 0x5da84fc
        public List<string> CraftCompleteSound { get; }

        // PORTED_RVA: 0x5da8504
        public string UseBehaviour { get; }

        // PORTED_RVA: 0x5da850c
        public bool ShowUseNotify { get; }

        // PORTED_RVA: 0x5da8514
        public List<string> GenderSprite { get; }

        // PORTED_RVA: 0x5da851c
        public Vector3 GenderOffset { get; }

        // PORTED_RVA: 0x5da8528
        public string SpriteMod { get; }

        // PORTED_RVA: 0x5da8530
        public string BoolFlag { get; }

        // PORTED_RVA: 0x5da8538
        public string ExpiringTerm { get; }

        // PORTED_RVA: 0x5da8540
        public Dictionary<string, string> CustomSprites { get; }

        // PORTED_RVA: 0x5da8548
        public string PoolItemId { get; }

        // PORTED_RVA: 0x5da8550
        public bool ShowTooltip { get; }

        // PORTED_RVA: 0x5da8558
        public bool ShowDamage { get; }

        // PORTED_RVA: 0x5da8560
        public bool ShowAttackSpeed { get; }

        // PORTED_RVA: 0x5da8568
        public bool ShowPerk { get; }

        // PORTED_RVA: 0x5da8570
        public bool ShowRank { get; }

        // PORTED_RVA: 0x5da8578
        public Dictionary<string, NetToCatchViewDescription> NetToCatch { get; }

        // PORTED_RVA: 0x5da8580
        public FurniturePreviewViewDescription Preview { get; }

        // PORTED_RVA: 0x5da8588
        public FurniturePreviewViewDescription PopUpPreview { get; }

        // PORTED_RVA: 0x5da8590
        public InventoryStackView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Sprite = descrNode.GetString("sprite", "");
            VideoView = descrNode.GetString("video_view", "");
            SpriteMod = descrNode.GetString("sprite_mod", "");
            BoolFlag = descrNode.GetString("bool_flag", "");
            Name = descrNode.GetString("name", "Name");
            if (descrNode.IsNode(_descriptionKey))
            {
                IDictionary<string, object> descriptionNode = descrNode.GetNode(_descriptionKey);
                DescriptionLabel = FactoryManager.Instance.Build<ILabel>(descriptionNode.GetString("type", ""), descriptionNode);
                HasDescriptionLabel = true;
            }
            else if (descrNode.IsStringList(_descriptionKey))
            {
                Descriptions = descrNode.GetStringList(_descriptionKey);
            }
            else
            {
                Description = descrNode.GetString(_descriptionKey, "Description");
            }
            FullDescription = descrNode.GetString("full_description", "FullDescription");
            Bodypart = descrNode.GetInt("bodypart", 0);
            IsHeadMask = descrNode.GetBool("is_head_mask", false);
            IsBuilderItem = descrNode.GetBool("is_builder_item", false);
            SoundUse = descrNode.GetString("sound_use", "");
            CraftCompleteSound = descrNode.GetStringList("craft_complete_sound");
            UseBehaviour = descrNode.GetString("use_behaviour", "");
            object useButtonText = descrNode.GetValue("use_behaviour_button_text", "ui_inventory_use_button");
            UseBehaviourButtonTextLabel = FactoryManager.Instance.Build<ILabel>(useButtonText);
            ShowUseNotify = descrNode.GetBool("show_use_notify", true);
            GenderSprite = descrNode.GetStringList("gender_sprite");
            GenderOffset = descrNode.GetVector3("gender_offset", default);
            ExpiringTerm = descrNode.GetString("expiring_term", "");
            CustomSprites = descrNode.TryGetDictionary("custom_sprites");
            PoolItemId = descrNode.GetString("pool_item_id", "");
            ShowTooltip = descrNode.GetBool("show_tooltip", true);
            ShowDamage = descrNode.GetBool("show_damage", true);
            ShowAttackSpeed = descrNode.GetBool("show_attack_speed", true);
            ShowPerk = descrNode.GetBool("show_perk", true);
            ShowRank = descrNode.GetBool("show_rank", true);
            Preview = new FurniturePreviewViewDescription(descrNode.TryGetNode("preview"));
            IDictionary<string, object> popUpPreviewNode = descrNode.TryGetNode("preview_popup");
            PopUpPreview = Equals(popUpPreviewNode, EmptyRaw.Default) ? Preview : new FurniturePreviewViewDescription(popUpPreviewNode);
            IDictionary<string, object> netToCatchNode = descrNode.TryGetNode("net_to_catch");
            if (netToCatchNode.Count > 0)
            {
                NetToCatch = new Dictionary<string, NetToCatchViewDescription>();
                foreach (KeyValuePair<string, object> entry in netToCatchNode)
                {
                    NetToCatch[entry.Key] = new NetToCatchViewDescription((IDictionary<string, object>)entry.Value);
                }
            }
        }

        // PORTED_RVA: 0x5da93a8
        public string GetSprite(IInventoryStack stack)
        {
            if (stack.AdditionalData.TryGetValue("sprite", out object value))
            {
                return value == null ? string.Empty : value.ToString();
            }
            return Sprite;
        }
    }
}
