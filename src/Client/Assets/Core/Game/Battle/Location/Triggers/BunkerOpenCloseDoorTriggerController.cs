// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerOpenCloseDoorTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerOpenCloseDoorTriggerController : LocationTriggerController
    {
        public string ListenTriggerId;
        public BunkerOpenCloseDoorTriggerContainer Container;
        #pragma warning disable 0169
        private Coroutine _coroutine;
        #pragma warning restore 0169

        // PORTED_RVA: 0x4ac12d8
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            Location.TriggerChanged += OnTriggerChanged;
            UpdateState(true);
        }

        // PORTED_RVA: 0x4ac13cc
        private void UpdateState(bool immediately)
        {
            bool flag = Location.CheckTrigger(ListenTriggerId);
            Container.Blocker.SetSafeActive(!flag);
            Container.TweenAnimation.Stop();
            if (flag)
            {
                Container.TweenAnimation.Play(immediately);
            }
            else
            {
                Container.TweenAnimation.PlayInvert(immediately);
            }
            Manager.SoundManager.PlaySound("sounds/other/metall_door_hydraulic");
        }

        // PORTED_RVA: 0x4ac14c0
        private void OnTriggerChanged(string triggerid, bool value)
        {
            if (triggerid == ListenTriggerId)
            {
                UpdateState(false);
            }
        }

        // PORTED_RVA: 0x4ac14f8
        public override bool CheckUse(CharacterModel model = default)
        {
            return false;
        }

        // PORTED_RVA: 0x4ac1500
        public override void Dispose()
        {
            if (Location != null)
            {
                Location.TriggerChanged -= OnTriggerChanged;
            }
        }

        // PORTED_RVA: 0x4ac1590
        public BunkerOpenCloseDoorTriggerController()
        {
        }
    }
}
