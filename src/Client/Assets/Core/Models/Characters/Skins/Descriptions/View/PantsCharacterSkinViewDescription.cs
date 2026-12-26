// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.PantsCharacterSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class PantsCharacterSkinViewDescription : MultiBodyPartSkinViewDescription
    {
        // PORTED_RVA: 0x5e55b10
        public override string NotificationMessage => "ui_reward_notify_new_pants_skin_label";

        // PORTED_RVA: 0x5e55b50
        public PantsCharacterSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e55b54
        public override Vector3 GetPivot(IInventoryCell bodyPartCell)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x5e55b98
        public override float GetScale(IInventoryCell bodyPartCell)
        {
            return 1f;
        }

        // PORTED_RVA: 0x5e55ba0
        public override int GetBodyPart(CharacterModel characterModel, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            if (!bodyPartCell.IsEmpty())
            {
                return defaultBodypart;
            }

            int gender = (int)characterModel.Stats["gender"].GetAmount();
            if (_genderBodyParts[gender].TryGetValue(partType, out object value))
            {
                return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }

            return defaultBodypart;
        }
    }
}
