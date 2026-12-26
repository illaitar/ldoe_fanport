// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineStatesController
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class SlotMachineStatesController : ControllerBase
    {
        [Space]
        [SerializeField]
        public SlotMachineAnimationState[] SlotMachineAnimationStates;

        private int _carJumpExp;
        private int _carJumpLevel;
        private ISoundUnit _sound;
        private IViewContext _viewContext;

        // PORTED_RVA: 0x4af8394
        public void Init(IViewContext viewContext)
        {
            _viewContext = viewContext;
            _carJumpExp = LdoePlayerPrefs.GetInt("car_jump_exp", 0);
            StopAnimations();
            UpdateMachineState();
        }

        // PORTED_RVA: 0x4af8838
        public void Inc()
        {
            SlotMachineAnimationState state = SlotMachineAnimationStates[_carJumpLevel];
            _carJumpExp += Random.Range(state.IncStepMin, state.IncStepMax + 1);
            UpdateMachineState();
        }

        // PORTED_RVA: 0x4af88a0
        public void AnimateMax()
        {
            _carJumpExp = SlotMachineAnimationStates.Last().Experience;
            UpdateMachineState();
        }

        // PORTED_RVA: 0x4af8344
        public void Reset()
        {
            _carJumpExp = 0;
            StopAnimations();
        }

        // PORTED_RVA: 0x4af8434
        private void StopAnimations()
        {
            for (int i = 0; i < SlotMachineAnimationStates.Length; i++)
            {
                SlotMachineAnimationState state = SlotMachineAnimationStates[i];
                if (state.Animation != null)
                {
                    state.Animation.StopAndReset();
                }
            }
        }

        // PORTED_RVA: 0x4af8518
        private void UpdateMachineState()
        {
            int previousLevel = _carJumpLevel;
            int newLevel = previousLevel;
            for (int i = 0; i < SlotMachineAnimationStates.Length; i++)
            {
                if (SlotMachineAnimationStates[i].Experience <= _carJumpExp)
                {
                    _carJumpLevel = i;
                    newLevel = i;
                }
            }

            if (newLevel == previousLevel)
            {
                return;
            }

            SlotMachineAnimationState targetState = SlotMachineAnimationStates[newLevel];
            for (int i = 0; i <= _carJumpLevel; i++)
            {
                SlotMachineAnimationState state = SlotMachineAnimationStates[i];
                if (state.Animation != null)
                {
                    state.Animation.Play(i != _carJumpLevel);
                }
            }

            if (!string.IsNullOrEmpty(targetState.SoundId))
            {
                _sound?.Stop();
                _sound = _viewContext.SoundManager.PlaySound(targetState.SoundId);
            }
        }

        // PORTED_RVA: 0x4af8900
        public override void Dispose()
        {
            StopAnimations();
            LdoePlayerPrefs.SetInt("car_jump_exp", _carJumpExp);
        }

        // PORTED_RVA: 0x4af897c
        public SlotMachineStatesController()
        {
        }
    }
}
