// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.SetUseTargetController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Characters;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class SetUseTargetController : MonoBehaviour
    {
        private const float SqrMinAngleDistance = 0.01f;
        private const float DetectAngle = 180f;
        private const float FacingCheckInterval = 0.25f;
        public bool CheckFacing;
        public UseLocationObjectController Controller;
        private readonly HashSet<CharacterController> _charactersInTriggerZone;
        private float _nextFacingCheckTime;

        // PORTED_RVA: 0x4ae9388
        private void OnTriggerEnter(Collider other)
        {
            if (Controller == null)
            {
                return;
            }
            if (!TryGetCharacterController(other, out CharacterController characterController) || !CanSetUseTarget(characterController))
            {
                return;
            }
            if (ShouldSetUseTarget(characterController.Model))
            {
                SetUseTarget(characterController);
            }
            _charactersInTriggerZone.Add(characterController);
        }

        // PORTED_RVA: 0x4ae96c4
        private void OnTriggerExit(Collider other)
        {
            if (TryGetCharacterController(other, out CharacterController characterController))
            {
                if (CanClearUseTarget(characterController))
                {
                    characterController.SetUseTarget(null);
                }
                _charactersInTriggerZone.Remove(characterController);
            }
        }

        // PORTED_RVA: 0x4ae982c
        private void Update()
        {
            if (!CheckFacing || _charactersInTriggerZone.Count == 0 || Time.time < _nextFacingCheckTime)
            {
                return;
            }
            _nextFacingCheckTime = Time.time + FacingCheckInterval;
            foreach (CharacterController characterController in _charactersInTriggerZone)
            {
                if (CanSetUseTarget(characterController) && ShouldSetUseTarget(characterController.Model))
                {
                    SetUseTarget(characterController);
                }
            }
        }

        // PORTED_RVA: 0x4ae99d8
        private void OnDisable()
        {
            foreach (CharacterController characterController in _charactersInTriggerZone)
            {
                if (CanClearUseTarget(characterController))
                {
                    characterController.SetUseTarget(null);
                }
            }
            _charactersInTriggerZone.Clear();
        }

        // PORTED_RVA: 0x4ae946c
        private bool TryGetCharacterController(Collider other, out CharacterController characterController)
        {
            characterController = null;
            DoorTriggerController trigger = other.GetComponent<DoorTriggerController>();
            if (trigger != null)
            {
                characterController = trigger.CharacterController;
                if (characterController != null)
                {
                    return trigger.CharacterModel != null;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ae9698
        private void SetUseTarget(CharacterController characterController)
        {
            characterController.Model.UseTarget.Item = Controller.LocationObject;
        }

        // PORTED_RVA: 0x4ae9b50
        private bool IsFacing(CharacterModel model)
        {
            Vector3 dir = Controller.LocationObjectModel.Position - model.Position;
            dir.y = 0f;
            if (dir.sqrMagnitude < SqrMinAngleDistance)
            {
                return true;
            }
            Vector3 forward = Quaternion.Euler(model.Rotation) * Vector3.forward;
            return Vector3.Angle(dir, forward) <= DetectAngle * 0.5f;
        }

        // PORTED_RVA: 0x4ae9564
        private bool CanSetUseTarget(CharacterController characterController)
        {
            if (characterController != null)
            {
                CharacterModel model = characterController.Model;
                if (model != null && !model.IsPlayerCreated && characterController.IsExistOnBattle)
                {
                    return !model.IsDead;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ae9614
        private bool ShouldSetUseTarget(CharacterModel model)
        {
            if (!CheckFacing || IsFacing(model))
            {
                return model.UseTarget.Item != Controller.LocationObject;
            }
            return false;
        }

        // PORTED_RVA: 0x4ae9760
        private bool CanClearUseTarget(CharacterController characterController)
        {
            if (characterController != null && characterController.IsExistOnBattle)
            {
                CharacterModel model = characterController.Model;
                if (model != null && !model.IsPlayerCreated)
                {
                    return model.UseTarget.Item == Controller.LocationObject;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ae9d78
        public SetUseTargetController()
        {
            CheckFacing = true;
            _charactersInTriggerZone = new HashSet<CharacterController>();
        }
    }
}
