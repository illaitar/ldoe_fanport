// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.CharacterSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class CharacterSkinViewDescription : CharacterSkinViewDescriptionBase
    {
        private readonly int _bodyPart;
        private readonly IDictionary<string, object> _meshModifications;

        // PORTED_RVA: 0x5e54938
        public override string NotificationMessage => "ui_reward_notify_new_backpack_skin_label";

        // PORTED_RVA: 0x5e54978
        public CharacterSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _bodyPart = descrNode.GetInt("body_part", 0);
            _meshModifications = global::Extensions.RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("mesh_modifications"));
        }

        // PORTED_RVA: 0x5e54e58
        public override int GetBodyPart(CharacterModel characterModel, IInventoryCell bodyPartCell, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            if (useCustomPreview && !CustomSkinPreviewSettings.IsEmpty && characterModel.Skins.GetSkin(Id).IsAvailable)
            {
                return -1;
            }

            if (!bodyPartCell.IsEmpty())
            {
                return _bodyPart;
            }

            return defaultBodypart;
        }

        // PORTED_RVA: 0x5e54fd4
        public override bool IsEquipped(CharacterModel characterModel, string partType)
        {
            return !characterModel.TaggedEquip[partType].IsEmpty();
        }

        // PORTED_RVA: 0x5e55048
        public override int GetBodyPartPreview(int gender, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            if (!CustomSkinPreviewSettings.IsEmpty && useCustomPreview)
            {
                return -1;
            }

            return _bodyPart;
        }

        // PORTED_RVA: 0x5e55104
        public override float GetScale(IInventoryCell bodyPartCell)
        {
            if (bodyPartCell.IsEmpty())
            {
                return 1f;
            }

            IDictionary<string, object> modificationNode = _meshModifications.TryGetNode(bodyPartCell.Stack.GetDescription().Id);
            if (modificationNode.TryGetValue("scale", out object scaleObj))
            {
                return Convert.ToSingle(scaleObj, CultureInfo.InvariantCulture);
            }

            return 1f;
        }

        // PORTED_RVA: 0x5e552cc
        public override Vector3 GetPivot(IInventoryCell bodyPartCell)
        {
            if (bodyPartCell.IsEmpty())
            {
                return Vector3.zero;
            }

            IDictionary<string, object> modificationNode = _meshModifications.TryGetNode(bodyPartCell.Stack.GetDescription().Id);
            List<float> pivotList = modificationNode.GetFloatList("pivot");
            return pivotList.Count > 0 ? pivotList.GetVector3() : Vector3.zero;
        }
    }
}
