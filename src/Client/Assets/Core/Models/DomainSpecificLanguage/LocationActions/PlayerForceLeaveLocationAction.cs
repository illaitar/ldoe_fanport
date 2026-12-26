// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerForceLeaveLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayerForceLeaveLocationAction : DelayLocationAction<PlayerForceLeaveLocationActionDescription>
    {
        // PORTED_RVA: 0x458c6e4, 0x458c780
        public event Action OnLeaveLocation;

        // PORTED_RVA: 0x458c81c
        public PlayerForceLeaveLocationAction(PlayerForceLeaveLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x458c894
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.Set("player", _context.Player);
            arguments.Set("location", _context.LocationModel);
            arguments.Set("global_map", _context.Player.Context.GlobalMap);
            Description.BeforeEnterLocationReward.Award(_context.Player, arguments);

            GlobalMapMovement globalMapMovement = _context.Player.GlobalMapMovement;
            GlobalMapViewDescription mapView = _context.References.GlobalMapsView[globalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[Description.LocationId];
            if (!string.IsNullOrEmpty(locationView.Event))
            {
                KeyValuePair<GlobalMapLocationDescription, GlobalMapMovement.PossibleEvent>? evt = globalMapMovement.TryGetEvent(locationView.Event);
                if (evt.HasValue)
                {
                    globalMapMovement.SpawnEventBehaviour(evt.Value.Key, evt.Value.Value);
                }
            }

            GlobalMapLocationDescription locDesc = globalMapMovement.GlobalMapDescription.Locations[Description.LocationId];
            globalMapMovement.SetLocation(locDesc, Description.LevelNumber, Description.EntranceId);
            _context.LocationModel.StopOnLeave();
            OnLeaveLocation?.Invoke();
        }
    }
}
