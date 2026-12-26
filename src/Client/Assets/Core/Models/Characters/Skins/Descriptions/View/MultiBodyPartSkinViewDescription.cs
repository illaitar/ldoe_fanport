// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.MultiBodyPartSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Globalization;
using Extensions;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public abstract class MultiBodyPartSkinViewDescription : CharacterSkinViewDescriptionBase
    {
        protected readonly IList<IDictionary<string, object>> _genderBodyParts;

        // PORTED_RVA: 0x5e558ac
        protected MultiBodyPartSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _genderBodyParts = descrNode.GetNodeList("gender_body_part");
        }

        // PORTED_RVA: 0x5e55928
        public override int GetBodyPartPreview(int gender, string partType, int defaultBodypart, bool useCustomPreview = true)
        {
            if (_genderBodyParts[gender].TryGetValue(partType, out object value))
            {
                return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }

            return defaultBodypart;
        }

        // PORTED_RVA: 0x5e559f0
        public override bool IsEquipped(CharacterModel characterModel, string partType)
        {
            string cellTag = CharacterSkinsView.PartTypeToCellsTag[partType];
            return !characterModel.TaggedEquip[cellTag].IsEmpty();
        }
    }
}
