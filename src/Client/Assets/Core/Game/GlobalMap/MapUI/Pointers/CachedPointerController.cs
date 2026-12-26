// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Pointers.CachedPointerController
using Assets.Core.Any;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Pointers
{
    public class CachedPointerController : SinglePoolItemController
    {
        public GameObject PointerGo;

        public MapFollowPointer Pointer;

        // PORTED_RVA: 0x4850d10
        public void Init(GameManager manager, Canvas canvas, Camera targetCamera)
        {
            ManagerInit(manager);
            Pointer.Init(canvas, targetCamera);
        }

        // PORTED_RVA: 0x4850d54
        public void Setup(CameraDrag mapCameraDrag)
        {
            Pointer.Setup(mapCameraDrag);
        }

        // PORTED_RVA: 0x4850e0c
        public void SetActive(bool active)
        {
            PointerGo.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4850e18
        public void Follow(Transform target)
        {
            PointerGo.SetSafeActive(true);
            Pointer.Follow(new FollowTransformTarget(target, true));
        }

        // PORTED_RVA: 0x4850ea8
        public void StopFollow()
        {
            Pointer.StopFollow();
        }

        // PORTED_RVA: 0x4850ec0
        public override void Prepare()
        {
            base.Prepare();
            PointerGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4850ee4
        public override void Dispose()
        {
            Pointer.StopFollow();
            Pointer.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x4850f24
        public CachedPointerController()
        {
        }
    }
}
