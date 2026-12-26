// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureController
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Builder.Workbench;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class WorkbenchAnimatedStructureController : WorkbenchStructureController
    {
        private readonly int _startAnimation;
        private readonly int _stopAnimation;
        private WorkbenchAnimatedStructureContainer _workbenchAnimatedStructureContainer;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4c56c40
        protected override void OnInit()
        {
            base.OnInit();
            _workbenchAnimatedStructureContainer = (WorkbenchAnimatedStructureContainer)Container;
        }

        // PORTED_RVA: 0x4c56d04
        private void StopAnimation()
        {
            StopSound();
            _workbenchAnimatedStructureContainer.WorkAnimator.SetTrigger(_stopAnimation);
        }

        // PORTED_RVA: 0x4c56dec
        private void StartAnimation()
        {
            PlaySound();
            _workbenchAnimatedStructureContainer.WorkAnimator.ResetTrigger(_stopAnimation);
            _workbenchAnimatedStructureContainer.WorkAnimator.SetTrigger(_startAnimation);
        }

        // PORTED_RVA: 0x4c56e38
        private void PlaySound()
        {
            if (!string.IsNullOrEmpty(_workbenchAnimatedStructureContainer.WorkSound))
            {
                _sound = Manager.SoundManager.PlaySound(_workbenchAnimatedStructureContainer.WorkSound, Container.Transform);
            }
        }

        // PORTED_RVA: 0x4c56d34
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4c56eb8
        protected override void WorkbenchOnStopped(IWorkbench workbench)
        {
            base.WorkbenchOnStopped(workbench);
            if (_workbenchAnimatedStructureContainer.WorkAnimator != null)
            {
                StopAnimation();
            }
        }

        // PORTED_RVA: 0x4c56f50
        protected override void OnStartFx()
        {
            base.OnStartFx();
            if (_workbenchAnimatedStructureContainer.WorkAnimator != null)
            {
                StartAnimation();
            }
        }

        // PORTED_RVA: 0x4c56fe0
        public WorkbenchAnimatedStructureController()
        {
            _startAnimation = Animator.StringToHash("Start");
            _stopAnimation = Animator.StringToHash("Stop");
        }
    }
}
