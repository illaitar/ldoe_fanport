// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.ItemTooltipDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class ItemTooltipDescription : Description, IItemTooltipDescription, IDescription, IIdentified
    {
        private readonly string _nameTerm;
        private readonly string _descriptionTerm;
        private readonly string[] _descriptionParameters;

        public string IconId { get; }

        // PORTED_RVA: 0x4fc7afc
        public ItemTooltipDescription(string id, IDictionary<string, object> data)
            : base(id, data)
        {
            _descriptionTerm = data.GetString("description", "");
            _descriptionParameters = data.GetStringList("description_parameters").ToArray();
            IconId = data.GetString("icon", "");
            _nameTerm = data.GetString("name", "");
        }

        // PORTED_RVA: 0x4fc7c64
        public string GetDescriptionText()
        {
            string translation = LocalizationManager.GetTermTranslation(_descriptionTerm, true, 0, true, false, null, null, true);
            if (_descriptionParameters.Length == 0)
            {
                return translation;
            }
            return string.Format(translation, _descriptionParameters);
        }

        // PORTED_RVA: 0x4fc7d10
        public string GetNameText()
        {
            return LocalizationManager.GetTermTranslation(_nameTerm, true, 0, true, false, null, null, true);
        }
    }
}
