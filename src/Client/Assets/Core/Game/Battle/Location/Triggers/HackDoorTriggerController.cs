// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.HackDoorTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public abstract class HackDoorTriggerController : BunkerDoorTriggerController
    {
        public Transform TargetTransform;
        public string DestructTool;
        public int HealthMax;
        private ActualProperty<Vector3> _usePoint;
        private int _health;

        // PORTED_RVA: 0x4ac1bec
        public int Health => _health;

        // PORTED_RVA: 0x4ac1bf4
        public override void PlaySoundOpen()
        {
            Manager.SoundManager.PlaySound("sounds_other_metall_door_break");
        }

        // PORTED_RVA: 0x4ac1c50
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _usePoint = new ActualProperty<Vector3>(Vector3.zero);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            _locationObject.SetProperty("use_point", _usePoint);
            _locationObject.SetAsPrimitiveProperty("destruct_tool", DestructTool);
            _health = HealthMax;
            _locationObject.SetAsPrimitiveProperty("is_broken", _health <= 1);
        }

        // PORTED_RVA: 0x4ac1ec4
        private Vector3 OnUpdateUsePoint()
        {
            return TargetTransform.position;
        }

        // PORTED_RVA: 0x4ac1edc
        public void IncHealth(int amount)
        {
            _health += amount;
            _locationObject.SetAsPrimitiveProperty("is_broken", _health <= 1);
        }

        // PORTED_RVA: 0x4ac1f5c
        public override void Dispose()
        {
            base.Dispose();
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }
        }

        // PORTED_RVA: 0x4ac1be4
        protected HackDoorTriggerController()
        {
        }
    }
}
