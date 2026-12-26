// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FarmSawmillStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FarmSawmillStructureController : global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.FarmSawmillStructureContainer _farmSawmillContainer;
        private global::Assets.Core.Game.Battle.LootObjects.LootChestProgressBarController _progressBar;
        private int _startTriggerId = global::UnityEngine.Animator.StringToHash("start");
        private int _workTriggerId = global::UnityEngine.Animator.StringToHash("work");
        private int _stopTriggerId = global::UnityEngine.Animator.StringToHash("stop");
        private global::Assets.Core.Manager.Audio.ISoundUnit _startSound;
        private global::Assets.Core.Manager.Audio.ISoundUnit _loopSound;

        // PORTED_RVA: 0x4c355a0
        public override string ControllerTag
        {
            get => "farm_sawmill";
        }

        // PORTED_RVA: 0x4c355e0
        protected override string SetBoxSound
        {
            get => "sounds_other_chest_zombie_drop_to_chopper";
        }

        // PORTED_RVA: 0x4c35620
        protected override void OnInit()
        {
            _farmSawmillContainer = (global::Assets.Core.Game.Battle.Builder.FarmSawmillStructureContainer)Container;
            base.OnInit();
        }

        // PORTED_RVA: 0x4c356e0
        protected override void OnAttach()
        {
            base.OnAttach();
            if (!WorkbenchFurniture.Workbench.Working)
            {
                return;
            }

            _farmSawmillContainer.WorkAnimator.ResetTrigger(_stopTriggerId);
            _farmSawmillContainer.WorkAnimator.SetTrigger(_workTriggerId);
            StartSound();
            CreateProgressBar();
        }

        // PORTED_RVA: 0x4c357ec
        private void StartSound()
        {
            if (!BattleController.IsSystemsWorking)
            {
                return;
            }

            _startSound = Manager.SoundManager.PlaySound("sounds_farm_circular_saw_start", Container.Transform);
            StartCoroutine(LoopSoundDelay());
        }

        // PORTED_RVA: 0x4c35ae0
        private global::System.Collections.IEnumerator LoopSoundDelay()
        {
            yield return new global::UnityEngine.WaitForSeconds(_startSound != null ? (float)(_startSound.Length * 0.9f) : 0.9f);
            _loopSound = Manager.SoundManager.PlaySound("sounds_farm_circular_saw_loop", Container.Transform);
            Manager.SoundManager.PlaySound("sounds_other_horde_incoming");
        }

        // PORTED_RVA: 0x4c35b74
        private void StopSound()
        {
            _loopSound?.Stop();
            _loopSound = null;
            if (!BattleController.IsSystemsWorking)
            {
                return;
            }

            Manager.SoundManager.PlaySound("sounds_farm_circular_saw_stop", Container.Transform);
        }

        // PORTED_RVA: 0x4c35c84
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return base.CheckUse(model) && !WorkbenchFurniture.Workbench.Working;
        }

        // PORTED_RVA: 0x4c35d50
        protected override void WorkbenchOnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStarted(workbench);
            CreateProgressBar();
            _farmSawmillContainer.WorkAnimator.ResetTrigger(_stopTriggerId);
            _farmSawmillContainer.WorkAnimator.SetTrigger(_startTriggerId);
            StartSound();
        }

        // PORTED_RVA: 0x4c35db8
        protected override void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStopped(workbench);
            DisposeProgressBar();
            _farmSawmillContainer.WorkAnimator.ResetTrigger(_startTriggerId);
            _farmSawmillContainer.WorkAnimator.SetTrigger(_stopTriggerId);
            StopSound();
        }

        // PORTED_RVA: 0x4c358a0
        private void CreateProgressBar()
        {
            _progressBar = Manager.CacheManager.Take<global::Assets.Core.Game.Battle.LootObjects.LootChestProgressBarController>(global::Assets.Core.Manager.CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new global::Assets.Core.Any.FollowTransformTarget(Transform, true), WorkbenchFurniture.Workbench.GetInverseProgress(), 1f, global::UnityEngine.Vector3.up * 160f);
        }

        // PORTED_RVA: 0x4c35e14
        private void DisposeProgressBar()
        {
            if (_progressBar != null)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x4c35eac
        public override void Dispose()
        {
            DisposeProgressBar();
            base.Dispose();
        }

        // PORTED_RVA: 0x4c35ec4
        public FarmSawmillStructureController()
        {
        }
    }
}
