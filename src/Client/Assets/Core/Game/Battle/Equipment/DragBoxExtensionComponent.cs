// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public abstract class DragBoxExtensionComponent : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Root;

        // PORTED_RVA: 0x4aa6a94
        // PORTED_RVA: 0x4aa6a9c
        protected global::Assets.Core.Manager.GameManager GameManager { get; private set; }

        // PORTED_RVA: 0x4aa6aa4
        // PORTED_RVA: 0x4aa6aac
        protected global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView Description { get; private set; }

        // PORTED_RVA: 0x4aa6ab4
        // PORTED_RVA: 0x4aa6abc
        protected bool IsInited { get; private set; }

        // PORTED_RVA: 0x4aa6678
        public void Init(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView description)
        {
            if (IsInited)
            {
                return;
            }

            GameManager = gameManager;
            Description = description;
            OnInit();
            IsInited = true;
        }

        // PORTED_RVA: 0x4aa69c4
        public void Dispose()
        {
            if (IsInited)
            {
                OnDispose();
                IsInited = false;
            }
        }

        protected abstract void OnInit();
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4aa6ac4
        protected DragBoxExtensionComponent()
        {
        }
    }
}
