// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerShowerController
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerShowerController : UseTriggerController, IUsedStructureController
    {
        public Transform WashTarget;
        public ParticleSystem WorkEffect;
        private ActualProperty<Vector3> _usePoint;

        // PORTED_RVA: 0x4ab9a34
        public override Transform Transform => WashTarget;

        // PORTED_RVA: 0x4ab9f40
        public override string ControllerTag => "cleanliness";

        // PORTED_RVA: 0x4ab9a3c
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _usePoint = new ActualProperty<Vector3>(Vector3.zero);
            _locationObject.SetProperty("use_point", _usePoint);
            _usePoint.UpdateProperty += OnUsePointUpdate;
        }

        // PORTED_RVA: 0x4ab9f28
        private Vector3 OnUsePointUpdate()
        {
            return WashTarget.position;
        }

        // PORTED_RVA: 0x4ab9f80
        public void StartFx()
        {
            if (WorkEffect != null)
            {
                WorkEffect.Play(true);
            }
        }

        // PORTED_RVA: 0x4aba004
        public void StopFx()
        {
            if (WorkEffect != null)
            {
                WorkEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // PORTED_RVA: 0x4aba088
        public override bool CheckUse(CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4aba090
        public override void Dispose()
        {
            base.Dispose();
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUsePointUpdate;
            }
        }

        // PORTED_RVA: 0x4aba28c
        public BunkerShowerController()
        {
        }
    }
}
