// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponPerkObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponPerkObjectLocationAction : AttackObjectLocationAction
    {
        private readonly CharacterModel _character;
        private readonly WeaponPerkObjectLocationActionDescription _weaponPerkObjectLocationActionDescription;

        // PORTED_RVA: 0x45ceb70
        public WeaponPerkObjectLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _weaponPerkObjectLocationActionDescription = (WeaponPerkObjectLocationActionDescription)description;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45cee68
        protected override void OnInit()
        {
            base.OnInit();
            _character.WeaponCell.StackAdded += OnWeaponCellChanged;
            _character.WeaponCell.StackRemoved += OnWeaponCellChanged;
        }

        // PORTED_RVA: 0x45cf010
        private void OnWeaponCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x45cf058
        protected override string GetPressedStateId()
        {
            return "weapon_perk_pressed";
        }

        // PORTED_RVA: 0x45cf098
        protected override bool Interact()
        {
            ILocationObject target = GetTarget();
            for (int i = 0; i < _weaponPerkObjectLocationActionDescription.UseResolverIds.Count; i++)
            {
                ILocationActionResolver resolver = _context.References.LocationActionResolversDescriptions[_weaponPerkObjectLocationActionDescription.UseResolverIds[i]];
                if (resolver.Check(_context, _owner, target, _reasoner))
                {
                    resolver.Resolve(_context, _owner, target);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x45cf2b4
        protected override bool CheckNeedToMove()
        {
            if (GetTarget() == null)
            {
                return false;
            }

            return base.CheckNeedToMove();
        }

        // PORTED_RVA: 0x45cf2e8
        protected override float GetAttackRange(BattleContext context, CharacterModel character)
        {
            return context.References.WeaponStatAmounts["attack_range"].Generate(
                context.Player,
                character.Weapon,
                character.WeaponStack);
        }

        // PORTED_RVA: 0x45cf414
        protected override void Disposed()
        {
            base.Disposed();
            if (_character != null)
            {
                _character.WeaponCell.StackAdded -= OnWeaponCellChanged;
                _character.WeaponCell.StackRemoved -= OnWeaponCellChanged;
            }
        }
    }
}
