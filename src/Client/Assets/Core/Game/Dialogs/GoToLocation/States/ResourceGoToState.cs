// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.ResourceGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public sealed class ResourceGoToState : GoToLocationViewStateBase<ResourceLocationRequirementDescription>
    {
        // PORTED_RVA: 0x500f328
        public ResourceGoToState(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            ResourceLocationRequirementDescription requirementDescription)
            : base(manager, container, locationDescription, requirementDescription)
        {
        }

        // PORTED_RVA: 0x500f3a0
        protected override void OnActivate()
        {
            _container.SetLocationAvailability(LocationAvailabilityState.BlockByResource);
            _container.UpdateRefreshButton(false);
            ValueTuple<int, int, Sprite> requiredResourceInfo = GetRequiredResourceInfo();
            _container.SetRequiredResource(
                new ValueTuple<int, int>(requiredResourceInfo.Item1, requiredResourceInfo.Item2),
                _requirementDescription.Description,
                requiredResourceInfo.Item3);
        }

        // PORTED_RVA: 0x500f474
        private ValueTuple<int, int, Sprite> GetRequiredResourceInfo()
        {
            double current = _manager.Player.Resources[_requirementDescription.ResourceId].GetAmount();
            double required = _requirementDescription.RequiredAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            Sprite icon = _manager.LoadManager.GetSprite(_manager.References.ResourceViewDescriptions[_requirementDescription.ResourceId].Icon);
            return new ValueTuple<int, int, Sprite>((int)current, (int)required, icon);
        }

        // PORTED_RVA: 0x500f754
        protected override void OnDeactivate()
        {
        }
    }
}
