// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.FishInventoryStackDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class FishInventoryStackDescription : LimitedInventoryStackDescription
    {
        // PORTED_RVA: 0x5d7ceac
        public float MaxHealth { get; }

        // PORTED_RVA: 0x5d7ceb4
        public float Regeneration { get; }

        // PORTED_RVA: 0x5d7cebc
        public float Speed { get; }

        // PORTED_RVA: 0x5d7cec4
        public int RodDurabilityDamage { get; }

        // PORTED_RVA: 0x5d7cecc
        public int Grade { get; }

        // PORTED_RVA: 0x5d7ced4
        public string FishingMinigame { get; }

        // PORTED_RVA: 0x5d7cedc
        public string FishingWithChestMinigame { get; }

        // PORTED_RVA: 0x5d7cee4
        public Vector2 MassRange { get; }

        // PORTED_RVA: 0x5d7ceec
        public string MassAmountCalculator { get; }

        // PORTED_RVA: 0x5d7cef4
        public string RecordResource { get; }

        // PORTED_RVA: 0x5d7cefc
        public bool IsMobile { get; }

        // PORTED_RVA: 0x5d7cf04
        public bool IsFullNotification { get; }

        // PORTED_RVA: 0x5d7cf0c
        public string FishCatchSound { get; }

        // PORTED_RVA: 0x5d7cf14
        public FishInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxHealth = descrNode.GetFloat("max_health", 0f);
            Regeneration = descrNode.GetFloat("regeneration", 0f);
            Speed = descrNode.GetFloat("speed", 0f);
            RodDurabilityDamage = descrNode.GetInt("rod_durability_damage", 0);
            Grade = descrNode.GetInt("grade", 0);
            FishingMinigame = descrNode.GetString("fishing_minigame", "");
            FishingWithChestMinigame = descrNode.GetString("fishing_with_chest_minigame", "");
            MassRange = descrNode.GetVector2("mass_range", default);
            MassAmountCalculator = descrNode.GetString("mass_amount_calculator", "");
            RecordResource = descrNode.GetString("record_resource", "");
            IsMobile = descrNode.GetBool("is_mobile", true);
            IsFullNotification = descrNode.GetBool("is_full_notification", true);
            FishCatchSound = descrNode.GetString("fish_catch_sound", "sounds_fishing_catch_fish");
        }
    }
}
