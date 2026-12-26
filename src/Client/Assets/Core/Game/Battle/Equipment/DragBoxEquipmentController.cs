// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public sealed class DragBoxEquipmentController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentContainer Container;
        private static readonly int Pick;
        private static readonly int Drop;

        // PORTED_RVA: 0x4aa69f4
        static DragBoxEquipmentController()
        {
            Pick = global::UnityEngine.Animator.StringToHash("Pick");
            Drop = global::UnityEngine.Animator.StringToHash("Drop");
        }

        // PORTED_RVA: 0x4aa6414
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView description)
        {
            ManagerInit(manager);
            CachedGo.SetActive(true);
            SetInfected(true);
            if (Container.Animator != null)
            {
                Container.Animator.SetTrigger(Pick);
            }
            foreach (global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent ext in Container.ExtensionComponents)
            {
                ext.Init(manager, description);
            }
        }

        // PORTED_RVA: 0x4aa66d0
        public void DropAnimate()
        {
            if (Container.Animator != null)
            {
                Container.Animator.SetTrigger(Drop);
            }
        }

        // PORTED_RVA: 0x4aa6798
        public void Init(global::Assets.Core.Manager.IObjectsCacheManager cacheManager)
        {
            InnerInit(cacheManager);
            CachedGo.SetActive(true);
            SetInfected(true);
        }

        // PORTED_RVA: 0x4aa6628
        public void SetInfected(bool state)
        {
            Container.NormalGo.SetSafeActive(!state);
            Container.InfectionGo.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4aa67d8
        public override void Prepare()
        {
            CachedGo.SetActive(false);
            CachedTransform.localPosition = global::UnityEngine.Vector3.zero;
            base.Prepare();
        }

        // PORTED_RVA: 0x4aa686c
        public override void Dispose()
        {
            base.Dispose();
            foreach (global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent ext in Container.ExtensionComponents)
            {
                ext.Dispose();
            }
        }

        // PORTED_RVA: 0x4aa69ec
        public DragBoxEquipmentController()
        {
        }
    }
}
