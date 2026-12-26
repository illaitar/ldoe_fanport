// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.AlarmLightTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class AlarmLightTriggerController : LightTriggerController
    {
        private AlarmLightTriggerContainer _alarmContainer;

        // PORTED_RVA: 0x4abf660
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId)
        {
            _alarmContainer = (AlarmLightTriggerContainer)Container;
            base.Init(manager, battleController, location, triggerId);
        }

        // PORTED_RVA: 0x4abf848
        protected override void OnLightEnable()
        {
            if (_alarmContainer.AlarmAnimation != null && !_alarmContainer.AlarmAnimation.isPlaying)
            {
                _alarmContainer.AlarmAnimation.Play();
            }
            if (_alarmContainer.AlertEmissionMaterial != null)
            {
                _alarmContainer.AlertEmissionMaterial.SetFloat(Shader.PropertyToID("_EmitValue"), 1f);
            }
            foreach (GameObject projection in _alarmContainer.Projections)
            {
                projection.SetSafeActive(true);
            }
        }

        // PORTED_RVA: 0x4abfa64
        protected override void OnLightDisable()
        {
            if (_alarmContainer.AlarmAnimation != null && _alarmContainer.AlarmAnimation.isPlaying)
            {
                _alarmContainer.AlarmAnimation.Stop();
            }
            if (_alarmContainer.AlertEmissionMaterial != null)
            {
                _alarmContainer.AlertEmissionMaterial.SetFloat(Shader.PropertyToID("_EmitValue"), 0f);
            }
            foreach (GameObject projection in _alarmContainer.Projections)
            {
                projection.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4abfc80
        public AlarmLightTriggerController()
        {
        }
    }
}
