// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.PlayerPerkGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public sealed class PlayerPerkGoToState : RequirementItemGoToStateBase
    {
        // PORTED_RVA: 0x500ef2c
        public PlayerPerkGoToState(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            LocationRequirementDescription requirementsDescription)
            : base(manager, container, locationDescription, requirementsDescription)
        {
        }

        // PORTED_RVA: 0x500f01c
        protected override void OnRequirementButtonClick()
        {
            base.OnRequirementButtonClick();
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "perk_id", _mapLocationViewDescription.RequiredPerk },
            };
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("character_effects", dialogParams));
        }
    }
}
