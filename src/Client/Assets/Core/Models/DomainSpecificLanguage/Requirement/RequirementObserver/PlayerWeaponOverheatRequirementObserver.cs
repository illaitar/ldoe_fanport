// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerWeaponOverheatRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerWeaponOverheatRequirementObserver : RequirementObserver<PlayerWeaponOverheatRequirement>
    {
        private OverheatInventoryStack _overheatWeaponStack;

        // PORTED_RVA: 0x47bd02c
        public PlayerWeaponOverheatRequirementObserver(IEntity entity, PlayerWeaponOverheatRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bd08c
        protected override void OnAttach()
        {
            if (_entity.Context.Player.Character.WeaponStack is OverheatInventoryStack overheatWeaponStack)
            {
                _overheatWeaponStack = overheatWeaponStack;
                _overheatWeaponStack.HeatingStateChanged += OnHeatingStateChanged;
            }
        }

        // PORTED_RVA: 0x47bd20c
        protected override void OnDetach()
        {
            if (_overheatWeaponStack != null)
            {
                _overheatWeaponStack.HeatingStateChanged -= OnHeatingStateChanged;
                _overheatWeaponStack = null;
            }
        }

        // PORTED_RVA: 0x47bd2bc
        private void OnHeatingStateChanged(bool isOverheat)
        {
            UpdateCompletedState();
        }
    }
}
