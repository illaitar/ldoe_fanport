// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.DefaultCharacterSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class DefaultCharacterSkinViewDescription : CharacterSkinViewDescriptionBase
    {
        private readonly int _overridedBodyPart;

        // PORTED_RVA: 0x5e55760
        public override string NotificationMessage => string.Empty;

        // PORTED_RVA: 0x5e557a0
        public DefaultCharacterSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _overridedBodyPart = descrNode.GetInt("body_part_override", -1);
        }

        // PORTED_RVA: 0x5e55818
        public override Vector3 GetPivot(IInventoryCell bodyPartCell)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x5e5585c
        public override float GetScale(IInventoryCell bodyPartCell)
        {
            return 1f;
        }

        // PORTED_RVA: 0x5e55864
        public override int GetBodyPart(CharacterModel characterModel, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            return defaultBodypart;
        }

        // PORTED_RVA: 0x5e5586c
        public override bool IsEquipped(CharacterModel characterModel, string partType)
        {
            return true;
        }

        // PORTED_RVA: 0x5e55874
        public override int GetBodyPartPreview(int gender, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            return defaultBodypart < 0 ? _overridedBodyPart : defaultBodypart;
        }
    }
}
