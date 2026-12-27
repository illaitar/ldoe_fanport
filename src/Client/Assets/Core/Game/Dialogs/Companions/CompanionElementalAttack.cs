// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionElementalAttack
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionElementalAttack : IElementalAttackModifierContainer
    {
        private bool _isResolved;
        private string _companionId;
        private string _weaponId;

        // PORTED_RVA: 0x5305cf0
        // PORTED_RVA: 0x5305cf8
        public bool IsActive { get; private set; }
        // PORTED_RVA: 0x5305d00
        // PORTED_RVA: 0x5305d08
        public bool IsFire { get; private set; }
        // PORTED_RVA: 0x5305d10
        // PORTED_RVA: 0x5305d18
        public Sprite Icon { get; private set; }
        // PORTED_RVA: 0x5305d20
        // PORTED_RVA: 0x5305d28
        public string Description { get; private set; }

        // PORTED_RVA: 0x52ff9c4
        public bool Refresh(GameManager manager, CompanionService companions, string companionId)
        {
            string weaponId = companions.GetPartyWeapon(companionId);
            if (_isResolved && _companionId == companionId && _weaponId == weaponId)
            {
                return false;
            }

            _isResolved = true;
            _companionId = companionId;
            _weaponId = weaponId;
            IsActive = false;
            IsFire = false;
            Icon = null;
            Description = null;

            References references = manager.References;
            if (!string.IsNullOrEmpty(weaponId) && references.Weapons.TryGetValue(weaponId, out WeaponDescription weapon))
            {
                IElementalAttackViewDescription attackView = references.ElementalDamageRules.GetAttackTypeView(weapon, null);
                attackView.Draw(this, manager.LoadManager.GetSprite);
                IsFire = references.CompanionsView.TryGet(companionId, out CompanionViewDescription view) &&
                         view.IsFireAttack(references.ElementalDamageRules.GetAttackType(weapon, null).Id);
            }

            return true;
        }

        // PORTED_RVA: 0x52ffcd4
        public void DrawIcon(VisualElement holder, VisualElement icon)
        {
            UiToolkitViewUtils.SetDisplayed(holder, IsActive);
            if (!IsActive)
            {
                return;
            }

            icon.style.backgroundImage = new StyleBackground(Background.FromSprite(Icon));
        }

        // PORTED_RVA: 0x52ffe14
        public void DrawFire(VisualElement holder)
        {
            UiToolkitViewUtils.SetDisplayed(holder, IsFire);
        }

        // PORTED_RVA: 0x5305d30
        public void SetElementalModifierActive(bool isActive)
        {
            IsActive = isActive;
        }

        // PORTED_RVA: 0x5305d38
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            Icon = spriteItem;
        }

        // PORTED_RVA: 0x5305d40
        public void SetElementalModifierDescription(string description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x52ff484
        public CompanionElementalAttack()
        {
        }
    }
}
