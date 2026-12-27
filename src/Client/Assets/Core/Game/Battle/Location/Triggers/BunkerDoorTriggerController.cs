// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerDoorTriggerController
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerDoorTriggerController : UseTriggerController
    {
        [Space]
        public bool Auto;
        [Space]
        public string ClosedNotify;
        private BunkerBattleController _bunkerBattleController;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x4abfc90
        public override string ControllerTag => "bunker_door";

        // PORTED_RVA: 0x4abfcd0
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _bunkerBattleController = battleController as BunkerBattleController;
            _locationObject.SetAsPrimitiveProperty("trigger_id", triggerId);
            _locationObject.SetAsPrimitiveProperty("requirement_id", RequirementId);
            _locationObject.SetAsPrimitiveProperty("player_requirement_id", PlayerRequirementId);
            _locationObject.SetAsPrimitiveProperty("closed_notify", ClosedNotify);
            if (location.CheckTrigger(triggerId))
            {
                if (Container.Animator != null)
                {
                    Container.Animator.SetTrigger("opened");
                }
                Open();
                return;
            }
            SetActiveObject(false);
            if (Auto && (Requirement != null || PlayerRequirement != null))
            {
                _coroutine = StartCoroutine(OpenObserverProcess());
            }
        }

        // PORTED_RVA: 0x4ac01f4
        private IEnumerator OpenObserverProcess()
        {
            while (!CheckRequirements())
            {
                yield return new WaitForSeconds(0.1f);
            }
            Open();
            Location.SetTrigger(Trigger, true);
            PlaySoundOpen();
            DisposeCoroutine();
        }

        // PORTED_RVA: 0x4ac0288
        public virtual void PlaySoundOpen()
        {
            Manager.SoundManager.PlaySound("sounds_other_metall_door_hydraulic");
        }

        // PORTED_RVA: 0x4ac02e4
        public bool CheckRequirements()
        {
            bool flag = Requirement == null || Requirement.Check(Location);
            bool flag2 = PlayerRequirement == null || PlayerRequirement.Check(Manager.Player);
            return flag && flag2;
        }

        // PORTED_RVA: 0x4ac0440
        private void DisposeCoroutine()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
        }

        // PORTED_RVA: 0x4ac0484
        public virtual void Open()
        {
            if (_bunkerBattleController != null)
            {
                _bunkerBattleController.OpenDoor(Coords);
            }
            Container.Collider.enabled = false;
            Container.Obstacle.enabled = false;
            if (Container.AttackCollider != null)
            {
                Container.AttackCollider.enabled = false;
            }
            foreach (RotateAnimation rotateAnimation in Container.RotateAnimations)
            {
                rotateAnimation.Play();
            }
            foreach (LineAnimation lineAnimation in Container.LineAnimations)
            {
                lineAnimation.Play();
            }
            SetActiveObject(true);
        }

        // PORTED_RVA: 0x4abffd4
        private void SetActiveObject(bool open)
        {
            foreach (GameObject item in Container.OpenObject)
            {
                item.SetActive(open);
            }
            foreach (GameObject item2 in Container.CloseObject)
            {
                item2.SetActive(!open);
            }
        }

        // PORTED_RVA: 0x4ac07c8
        public override bool CheckUse(CharacterModel model = default)
        {
            return Location != null && !Location.CheckTrigger(Trigger);
        }

        // PORTED_RVA: 0x4ac07fc
        public override void Dispose()
        {
            DisposeCoroutine();
            base.Dispose();
        }

        // PORTED_RVA: 0x4ac0814
        public BunkerDoorTriggerController()
        {
        }
    }
}
