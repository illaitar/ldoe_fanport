// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.SuitCharacterSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class SuitCharacterSkinViewDescription : MultiBodyPartSkinViewDescription
    {
        // PORTED_RVA: 0x5e55e28
        public override string NotificationMessage => "ui_reward_notify_new_outfit_skin_label";

        // PORTED_RVA: 0x5e55e68
        public SuitCharacterSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e55e6c
        public override Vector3 GetPivot(IInventoryCell bodyPartCell)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x5e55eb0
        public override float GetScale(IInventoryCell bodyPartCell)
        {
            return 1f;
        }

        // PORTED_RVA: 0x5e55eb8
        public override int GetBodyPart(CharacterModel characterModel, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            int gender = (int)characterModel.Stats["gender"].GetAmount();
            IDictionary<string, object> genderBodyParts = _genderBodyParts[gender];
            if (!bodyPartCell.IsEmpty())
            {
                if (genderBodyParts.TryGetValue(partType, out object value))
                {
                    return Convert.ToInt32(value, CultureInfo.InvariantCulture);
                }

                return defaultBodypart;
            }

            return GetDefaultBodyPart(characterModel, genderBodyParts, bodyPartCell, partType, defaultBodypart, useCustomPreview);
        }

        // PORTED_RVA: 0x5e56170
        private int GetDefaultBodyPart(CharacterModel characterModel, IDictionary<string, object> genderBodyParts, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview)
        {
            foreach (KeyValuePair<string, CharacterSkin> pair in characterModel.Skins.CurrentSkins)
            {
                foreach (string part in pair.Value.Description.BodyParts)
                {
                    if (genderBodyParts.ContainsKey(part) && partType == part && !pair.Value.ViewDescription.Id.Equals(Id))
                    {
                        return pair.Value.ViewDescription.GetBodyPart(characterModel, bodyPartCell, partType, defaultBodypart, useCustomPreview);
                    }
                }
            }

            return defaultBodypart;
        }
    }
}
