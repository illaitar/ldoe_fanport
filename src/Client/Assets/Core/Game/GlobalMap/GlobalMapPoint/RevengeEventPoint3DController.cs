// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.RevengeEventPoint3DController
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class RevengeEventPoint3DController : NamedEventPoint3DController
    {
        public bool Inverse;

        public LineRenderer Line;

        // PORTED_RVA: 0x4858e64
        public override void Init(GameManager manager, Vector3 position)
        {
            base.Init(manager, position);
            SetupLine();
        }

        // PORTED_RVA: 0x4858e7c
        private void SetupLine()
        {
            Line.positionCount = 2;
            Line.SetPosition(0, Inverse ? CachedTransform.position : Vector3.zero);
            Line.SetPosition(1, Inverse ? Vector3.zero : CachedTransform.position);
        }

        // PORTED_RVA: 0x4858f98
        public override void Prepare()
        {
            base.Prepare();
            Line.positionCount = 0;
        }

        // PORTED_RVA: 0x4858fc4
        public RevengeEventPoint3DController()
        {
        }
    }
}
