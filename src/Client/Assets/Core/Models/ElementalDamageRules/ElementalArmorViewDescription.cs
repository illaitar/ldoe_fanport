// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalArmorViewDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalArmorViewDescription : Description.Description, IElementalArmorViewDescription, IDescription, IIdentified
    {
        private readonly string _icon;
        private readonly Color32 _iconColor;
        private readonly Color32 _disabledIconColor;
        private readonly Color32 _backgroundColor;
        private readonly Color32 _disabledBackgroundColor;
        private readonly IRicochetsViewDescription _ricochetsViewDescription;

        // PORTED_RVA: 0x5e28874
        public ElementalArmorViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _icon = descrNode.GetString("icon", string.Empty);
            _iconColor = descrNode.GetColor32("icon_color");
            _disabledIconColor = descrNode.GetColor32("disabled_icon_color", Consts.DefaultDisabledArmorIconColor);
            _backgroundColor = descrNode.GetColor32("background_color");
            _disabledBackgroundColor = descrNode.GetColor32("disabled_background_color", Consts.DefaultDisabledArmorBackgroundColor);
            if (descrNode.TryGetValue("ricochet_view", out object value))
            {
                _ricochetsViewDescription = new RicochetsViewDescription((IDictionary<string, object>)value);
            }
            else
            {
                _ricochetsViewDescription = VoidRicochetsViewDescription.Instance;
            }
        }

        // PORTED_RVA: 0x5e28b90
        public Color32 GetColorForHealthBarBackground()
        {
            return _backgroundColor;
        }

        // PORTED_RVA: 0x5e28b98
        public bool TryGetRicochetView(string ricochetType, ElementalDamageRulesDescription damageRules, out RicochetViewDescription ricochetView)
        {
            if (!_ricochetsViewDescription.Enabled)
            {
                ricochetView = null;
                return false;
            }
            return _ricochetsViewDescription.TryGetRicochetView(ricochetType, out ricochetView);
        }

        // PORTED_RVA: 0x5e28cdc
        public void Draw(ElementalArmorViewContext context)
        {
            ArmorItemContainer armorItem = context.ArmorItems[context.CurrentArmorIndex];
            armorItem.ElementalArmorEquippedState.State = 1;
            context.StateBackground.State = 1;
            armorItem.ElementalArmorTypeIcon.sprite = context.GetSprite(_icon);
            context.IconBackground.color = _backgroundColor;
            if (context.ArmorModel.Enabled)
            {
                armorItem.ElementalArmorEnabledState.State = 1;
                armorItem.ElementalArmorTypeIcon.color = _iconColor;
                armorItem.ElementalArmorBackground.color = _backgroundColor;
            }
            else
            {
                armorItem.ElementalArmorEnabledState.State = 0;
                armorItem.ElementalArmorTypeIcon.color = _disabledIconColor;
                armorItem.ElementalArmorBackground.color = _disabledBackgroundColor;
            }
        }
    }
}
