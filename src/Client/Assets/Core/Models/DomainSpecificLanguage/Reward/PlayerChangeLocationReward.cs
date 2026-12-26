// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerChangeLocationReward
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerChangeLocationReward : Reward
    {
        private readonly string _locationId;
        private readonly int _levelNumber;
        private readonly string _entranceId;

        // PORTED_RVA: 0x47090d4
        public PlayerChangeLocationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _locationId = descrNode.GetString("location_id", "");
            _levelNumber = descrNode.GetInt("level_number", 0);
            _entranceId = descrNode.GetString("entrance_id", "");
        }

        // PORTED_RVA: 0x47091cc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GlobalMapMovement globalMapMovement = entity.Context.Player.GlobalMapMovement;
            bool isInsideLocation = globalMapMovement.IsInsideLocation;
            GlobalMapLocationViewDescription locationView = entity.Context.References.GlobalMapsView[globalMapMovement.GlobalMapDescription.Id].Locations[_locationId];
            if (!string.IsNullOrEmpty(locationView.Event))
            {
                KeyValuePair<GlobalMapLocationDescription, GlobalMapMovement.PossibleEvent>? possibleEvent = globalMapMovement.TryGetEvent(locationView.Event);
                if (possibleEvent.HasValue)
                {
                    globalMapMovement.SpawnEventBehaviour(possibleEvent.Value.Key, possibleEvent.Value.Value);
                }
            }

            DropDragBox(entity, isInsideLocation);
            globalMapMovement.SetLocation(globalMapMovement.GlobalMapDescription.Locations[_locationId], _levelNumber, _entranceId);
            entity.Context.Location?.StopOnLeave();
            if (!isInsideLocation)
            {
                EnterLocation(entity);
            }

            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x4709880
        private void EnterLocation(IEntity entity)
        {
            if (entity.Context.ModelView.ViewContext.SceneController is GlobalMapController globalMapController)
            {
                globalMapController.PlayerModelView.EnteredLocation?.Invoke();
            }
        }

        // PORTED_RVA: 0x47095a0
        private void DropDragBox(IEntity entity, bool isInsideLocation)
        {
            if (isInsideLocation && CheckDropDragBox(entity))
            {
                BattleController battleController = entity.Context.Player.Context.ModelView.ViewContext.SceneController as BattleController;
                if (battleController != null)
                {
                    battleController.Characters[entity.Context.Player.Character].DragBoxDrop(false);
                }
            }
        }

        // PORTED_RVA: 0x4709a00
        private bool CheckDropDragBox(IEntity entity)
        {
            return !entity.Context.Player.Character.DragBox.InventoryParts[0].Cells[0].IsEmpty();
        }
    }
}
