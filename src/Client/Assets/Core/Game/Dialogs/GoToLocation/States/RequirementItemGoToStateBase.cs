// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.RequirementItemGoToStateBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public abstract class RequirementItemGoToStateBase : GoToLocationViewStateBase<LocationRequirementDescription>
    {
        // PORTED_RVA: 0x500efa4
        protected RequirementItemGoToStateBase(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            LocationRequirementDescription requirementsDescription)
            : base(manager, container, locationDescription, requirementsDescription)
        {
        }

        // PORTED_RVA: 0x500f1d8
        protected override void OnActivate()
        {
            _container.RequirementButton.onClick.AddListener(OnRequirementButtonClick);
            _container.SetLocationAvailability(LocationAvailabilityState.TransportRequired, _requirementDescription.Description);
            _container.UpdateRefreshButton(false);
        }

        // PORTED_RVA: 0x500f17c
        protected virtual void OnRequirementButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
        }

        // PORTED_RVA: 0x500f2a0
        protected override void OnDeactivate()
        {
            _container.RequirementButton.onClick.RemoveListener(OnRequirementButtonClick);
        }
    }
}
