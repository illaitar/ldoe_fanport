// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DragBoxWorkbenchStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class DragBoxWorkbenchStructureController : global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureContainer _dragBoxWorkbenchContainer;
        private global::Assets.Core.Models.Builder.Workbench.View.DragBoxWorkbenchView _workbenchView;
        private global::Assets.Core.Manager.Audio.ISoundUnit _loopSoundUnit;
        private global::UnityEngine.Coroutine _loopSoundCoroutine;

        // PORTED_RVA: 0x4c2ff44
        protected override string SetBoxSound
        {
            get => "sounds_other_chest_zombie_drop_to_chopper";
        }

        // PORTED_RVA: 0x4c2ff84
        protected override void OnInit()
        {
            base.OnInit();
            _dragBoxWorkbenchContainer = (global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureContainer)Container;
        }

        // PORTED_RVA: 0x4c30044
        public override void Dispose()
        {
            base.Dispose();
            _loopSoundUnit?.Stop();
            _loopSoundUnit = null;
            if (_loopSoundCoroutine != null)
            {
                StopCoroutine(_loopSoundCoroutine);
            }

            _loopSoundCoroutine = null;
        }

        // PORTED_RVA: 0x4c3011c
        protected override void OnAttach()
        {
            base.OnAttach();
            _workbenchView = (global::Assets.Core.Models.Builder.Workbench.View.DragBoxWorkbenchView)Manager.References.WorkbenchesView[WorkbenchFurniture.Workbench.Id];
            if (WorkbenchFurniture.Workbench.Working)
            {
                StartSound();
            }
        }

        // PORTED_RVA: 0x4c303c8
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return base.CheckUse(model) && BattleController.IsHome;
        }

        // PORTED_RVA: 0x4c30400
        public override void TakeTheBox(global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            controller.CharacterContainer.AnimatorController.TakeTheBox(1, null);
            StartCoroutine(DelayedTakeBox(0.7f, selectedCell));
        }

        // PORTED_RVA: 0x4c30464
        private global::System.Collections.IEnumerator DelayedTakeBox(float delay, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_characterModel.IsDead)
            {
                yield break;
            }

            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound(GetBoxSound);
            }

            _characterDragBoxCell.Add(selectedCell.Stack);
            selectedCell.Clear();
        }

        // PORTED_RVA: 0x4c30524
        protected override void OnUpdateViewState(int viewState)
        {
            base.OnUpdateViewState(viewState);
            if (_dragBoxWorkbenchContainer.IsInWorkState != null)
            {
                _dragBoxWorkbenchContainer.IsInWorkState.State = WorkbenchFurniture.Workbench.Working ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4c30658
        protected override void WorkbenchOnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStarted(workbench);
            StartSound();
        }

        // PORTED_RVA: 0x4c3067c
        protected override void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStopped(workbench);
            StopSound();
        }

        // PORTED_RVA: 0x4c30334
        private void StartSound()
        {
            if (!BuilderController.BattleController.IsSystemsWorking || _workbenchView == null)
            {
                return;
            }

            var startSound = Manager.SoundManager.PlaySound(_workbenchView.StartWorkbenchSound, Container.Transform);
            _loopSoundCoroutine = StartCoroutine(LoopSoundDelay(startSound));
        }

        // PORTED_RVA: 0x4c307a0
        private global::System.Collections.IEnumerator LoopSoundDelay(global::Assets.Core.Manager.Audio.ISoundUnit startSound)
        {
            yield return new global::UnityEngine.WaitForSeconds(startSound != null ? (float)startSound.Length : 1f);
            _loopSoundUnit = Manager.SoundManager.PlaySound(_workbenchView.LoopWorkbenchSound, Container.Transform);
            _loopSoundCoroutine = null;
        }

        // PORTED_RVA: 0x4c30694
        private void StopSound()
        {
            _loopSoundUnit?.Stop();
            _loopSoundUnit = null;
            if (!BuilderController.BattleController.IsSystemsWorking || _workbenchView == null)
            {
                return;
            }

            Manager.SoundManager.PlaySound(_workbenchView.StopWorkbenchSound, Container.Transform);
        }

        // PORTED_RVA: 0x4c30850
        public DragBoxWorkbenchStructureController()
        {
        }
    }
}
