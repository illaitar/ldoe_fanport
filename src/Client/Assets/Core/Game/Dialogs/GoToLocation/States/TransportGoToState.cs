// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.TransportGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public sealed class TransportGoToState : RequirementItemGoToStateBase
    {
        // PORTED_RVA: 0x500f6dc
        public TransportGoToState(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            LocationRequirementDescription requirementsDescription)
            : base(manager, container, locationDescription, requirementsDescription)
        {
        }

        // PORTED_RVA: 0x500f75c
        protected override void OnActivate()
        {
            base.OnActivate();
            InitAutoPass();
        }

        // PORTED_RVA: 0x500f7ac
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            DisposeAutoPass();
        }

        // PORTED_RVA: 0x500f7fc
        protected override void OnRequirementButtonClick()
        {
            base.OnRequirementButtonClick();
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "recipe_id", _mapLocationViewDescription.RequiredRecipe },
            };
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", dialogParams));
        }
    }
}
