// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class LyingObjectContainer : global::Client.Game.Battle.Location.Generation.HelperTools.LocationObjectBaseContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        public global::UnityEngine.Transform RootTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Target.UseLocationObjectController UseController;
        public global::EnterLocationObjectController EnterController;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Location.PhysicalCollisionController[] PhysicalCollisionControllers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider[] TargetColliders;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider[] ResourceCheckers;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer[] _renderers;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MiniMapIcon;
        [global::UnityEngine.HideInInspector]
        public global::UnityEngine.GameObject MiniMapIconCustom;
        protected global::Assets.Core.Manager.IViewContext ViewContext;

        // PORTED_RVA: 0x4aeee84
        public global::UnityEngine.Collider[] ObjectResourceCheckers => ResourceCheckers;

        // PORTED_RVA: 0x4aeee8c
        public virtual void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
        }

        // PORTED_RVA: 0x4aeee94
        public void SetVisible(bool state)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].gameObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4aeef0c
        public global::UnityEngine.Transform GetTransform()
        {
            return RootTransform;
        }

        // PORTED_RVA: 0x4aeef14
        public virtual global::UnityEngine.Transform GetHpBarTransform()
        {
            return RootTransform;
        }

        // PORTED_RVA: 0x4aeef1c
        public virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x4aea238
        public LyingObjectContainer()
        {
        }

        // PORTED_RVA: 0x4aeef20
        global::UnityEngine.Coroutine global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StartCoroutine(global::System.Collections.IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4aeef28
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::UnityEngine.Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4aeef30
        void global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer.StopCoroutine(global::System.Collections.IEnumerator routine)
        {
            StopCoroutine(routine);
        }
    }
}
