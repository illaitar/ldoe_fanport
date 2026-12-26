// PORTED_CLASS: Core.Game.Battle.Builder.WallDamageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using UnityEngine;

namespace Core.Game.Battle.Builder
{
    public class WallDamageController : ControllerBase
    {
        private IBuilding _building;
        private bool _inited;

        // PORTED_RVA: 0x5c261b0
        public IBuilding Building
        {
            get => _building;
        }

        // PORTED_RVA: 0x5c261b8
        public void Init(GameManager manager, IBuilding building)
        {
            _building = building;
            _inited = true;
        }

        // PORTED_RVA: 0x5c261e0
        public void OnTriggerEnter(Collider other)
        {
            if (!_inited)
            {
                return;
            }
            var trigger = other.GetComponent<DoorTriggerController>();
            if (trigger == null)
            {
                return;
            }
            var characterController = trigger.CharacterController;
            var characterModel = trigger.CharacterModel;
            if (!characterController.IsExistOnBattle)
            {
                AnalyticsManager.TrackClientError(
                    "error_id_32_reason_avatar_" + characterModel.AvatarDescription.Id + "_location_" + characterController.GetLocationId(),
                    "");
                return;
            }
            if (!_building.IsBroken && _building.CheckToAggro(characterModel.Context.Location))
            {
                characterController.AttachWall(this);
            }
        }

        // PORTED_RVA: 0x5c26480
        private void OnTriggerExit(Collider other)
        {
            if (!_inited)
            {
                return;
            }
            var trigger = other.GetComponent<DoorTriggerController>();
            if (trigger == null)
            {
                return;
            }
            trigger.CharacterController.DetachWall(this);
        }

        // PORTED_RVA: 0x5c26540
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x5c26544
        public WallDamageController()
        {
        }
    }
}
