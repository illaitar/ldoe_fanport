// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalAttackViewDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalAttackViewDescription : Description.Description, IElementalAttackViewDescription, IDescription, IIdentified
    {
        private readonly string _icon;
        private readonly string _description;

        // PORTED_RVA: 0x5e29cb4
        public ElementalAttackViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _icon = descrNode.GetString("icon", string.Empty);
            _description = descrNode.GetString("description", string.Empty);
        }

        // PORTED_RVA: 0x5e29d94
        public IElementalAttackModifierViewContext GetViewContext()
        {
            return new ElementalAttackModifierViewContext(true, _icon);
        }

        // PORTED_RVA: 0x5e29e04
        public void Draw(IElementalAttackModifierContainer container, Func<string, Sprite> getSprite)
        {
            container.SetElementalModifierActive(true);
            container.SetElementalModifierSpriteItem(getSprite(_icon));
            container.SetElementalModifierDescription(LocalizationManager.GetTermTranslation(_description));
        }
    }
}
