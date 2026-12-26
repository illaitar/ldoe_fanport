// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatAnimationsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatAnimationsController
    {
        private readonly Descriptions<CatAnimationsDescription> _catAnimations;
        private readonly CatPlacementSlotDescription _slotDescription;
        private readonly Animator _catAnimator;
        private readonly Dictionary<int, List<string>> _availableAnimations = new Dictionary<int, List<string>>();
        private float _triggerChangeChance;
        private const float TriggerChanceIncrementStep = 0.05f;
        private int _currentIdleMode = -1;

        // PORTED_RVA: 0x4be7a08
        private static readonly int IdleMode = Animator.StringToHash("IdleMode");

        // PORTED_RVA: 0x4be7458
        public void UpdateAnimations()
        {
            UpdateAvailableTriggers();
        }

        // PORTED_RVA: 0x4be751c
        public CatAnimationsController(GameManager gameManager, CatPlacementSlotDescription slotDescription, Animator catAnimator)
        {
            _catAnimations = gameManager.References.FurnitureCatsDescription.CatAnimations;
            _slotDescription = slotDescription;
            _catAnimator = catAnimator;
            SetupAvailableAnimations();
            int mode = _availableAnimations.ElementAt(Random.Range(0, _availableAnimations.Count)).Key;
            ChangeAnimationIdleMode(mode);
        }

        // PORTED_RVA: 0x4be768c
        private void SetupAvailableAnimations()
        {
            foreach (string idleGroup in _slotDescription.IdleGroups)
            {
                _availableAnimations[_catAnimations[idleGroup].IdleMode] =
                    _catAnimations[idleGroup].AllowedTriggers.Where(item => !_slotDescription.ExcludeTriggers.Contains(item)).ToList();
            }
        }

        // PORTED_RVA: 0x4be745c
        private void UpdateAvailableTriggers()
        {
            if (IsUpdateTrigger())
            {
                SetTrigger(_availableAnimations[_currentIdleMode].Random());
            }
        }

        // PORTED_RVA: 0x4be79ac
        private bool IsUpdateTrigger()
        {
            _triggerChangeChance += TriggerChanceIncrementStep;
            bool result = Random.value < _triggerChangeChance;
            if (result)
            {
                _triggerChangeChance = 0f;
            }
            return result;
        }

        // PORTED_RVA: 0x4be7924
        private void ChangeAnimationIdleMode(int newMode)
        {
            _catAnimator.SetInteger(IdleMode, newMode);
            _currentIdleMode = newMode;
        }

        // PORTED_RVA: 0x4be79f0
        private void SetTrigger(string trigger)
        {
            _catAnimator.SetTrigger(trigger);
        }
    }
}
