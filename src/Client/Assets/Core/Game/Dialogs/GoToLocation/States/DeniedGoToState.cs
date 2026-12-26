// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.DeniedGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public sealed class DeniedGoToState : GoToLocationViewStateBase<LocationRequirementDescription>
    {
        // PORTED_RVA: 0x500eb48
        public DeniedGoToState(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            LocationRequirementDescription requirementsDescription)
            : base(manager, container, locationDescription, requirementsDescription)
        {
        }

        // PORTED_RVA: 0x500ebc0
        protected override void OnActivate()
        {
            _container.SetLocationAvailability(LocationAvailabilityState.LevelRequired, _requirementDescription.Description);
            _container.UpdateRefreshButton(false);
            if (!AutoPassDisabled())
            {
                InitAutoPass();
            }
        }

        // PORTED_RVA: 0x500ec88
        protected override void OnDeactivate()
        {
            if (!AutoPassDisabled())
            {
                DisposeAutoPass();
            }
        }

        // PORTED_RVA: 0x500ec68
        private bool AutoPassDisabled()
        {
            return !_requirementDescription.AutoPassAllowed;
        }
    }
}
