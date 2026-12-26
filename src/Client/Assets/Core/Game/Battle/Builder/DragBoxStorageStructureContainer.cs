// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DragBoxStorageStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DragBoxStorageStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animator _animatorController;
        [global::UnityEngine.SerializeField]
        private string _setDragBoxAnimationTrigger;
        // PORTED_RVA: 0x4c2feec
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase StorageFillViewState { get; private set; }
        // PORTED_RVA: 0x4c2ff04
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.Transform DragBoxRoot { get; private set; }
        // PORTED_RVA: 0x4c2ff1c
        [field: global::UnityEngine.SerializeField]
        public float DelayBeforeDisposeBox { get; private set; }
        // PORTED_RVA: 0x4c2ff2c
        [field: global::UnityEngine.SerializeField]
        public float DelayAfterDisposeBox { get; private set; }

        // PORTED_RVA: 0x4c2fb40
        public void SetDragBoxAnimation()
        {
            if (_animatorController != null)
            {
                _animatorController.SetTrigger(_setDragBoxAnimationTrigger);
            }
        }

        // PORTED_RVA: 0x4c2e8a0
        public void SetStorageFillView(int state)
        {
            if (StorageFillViewState != null)
            {
                StorageFillViewState.State = state;
            }
        }

        // PORTED_RVA: 0x4c2ff3c
        public DragBoxStorageStructureContainer()
        {
        }
    }
}
