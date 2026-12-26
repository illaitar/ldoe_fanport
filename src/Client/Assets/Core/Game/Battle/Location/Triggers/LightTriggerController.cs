// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.LightTriggerController
using System.Collections;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class LightTriggerController : ControllerBase
    {
        public LightTriggerContainer Container;
        protected GameManager Manager;

        // PORTED_RVA: 0x4ac2064
        public string Trigger { get; private set; }

        // PORTED_RVA: 0x4ac2074
        public LocationModel Location { get; private set; }

        // PORTED_RVA: 0x4abf73c
        public virtual void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId)
        {
            Manager = manager;
            Location = location;
            Trigger = triggerId;
            bool state = string.IsNullOrEmpty(Trigger) || Location.CheckTrigger(Trigger);
            CheckState(state);
            Location.TriggerChanged += LocationOnTriggerChanged;
        }

        // PORTED_RVA: 0x4ac2084
        private void CheckState(bool state)
        {
            if (Container.InvertTrigger ? !state : state)
            {
                OnLightEnable();
            }
            else
            {
                OnLightDisable();
            }
        }

        // PORTED_RVA: 0x4ac20d0
        protected virtual void OnLightEnable()
        {
            Container.CustomPointLight.On = true;
            Container.CustomPointLight.IsDirty = true;
            if (Container.LifeTime > 0f)
            {
                StopAllCoroutines();
                StartCoroutine(AutoDisabled());
            }
        }

        // PORTED_RVA: 0x4ac2130
        private IEnumerator AutoDisabled()
        {
            yield return new WaitForSeconds(Container.LifeTime);
            OnLightDisable();
        }

        // PORTED_RVA: 0x4ac21c4
        protected virtual void OnLightDisable()
        {
            StopAllCoroutines();
            Container.CustomPointLight.On = false;
            Container.CustomPointLight.IsDirty = true;
        }

        // PORTED_RVA: 0x4ac21fc
        private void LocationOnTriggerChanged(string triggerId, bool value)
        {
            if (!(Trigger != triggerId))
            {
                CheckState(value);
            }
        }

        // PORTED_RVA: 0x4ac223c
        public override void Dispose()
        {
            Location.TriggerChanged -= LocationOnTriggerChanged;
            StopAllCoroutines();
            Location = null;
            Manager = null;
        }

        // PORTED_RVA: 0x4abfc88
        public LightTriggerController()
        {
        }
    }
}
