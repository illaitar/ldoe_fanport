// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.MinePoolController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class MinePoolController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Equipment.MinePoolContainer Container;
        private global::UnityEngine.Vector3 _originPosition;
        private global::UnityEngine.Transform _originParent;

        // PORTED_RVA: 0x4aab8cc
        public void Init()
        {
            _originParent = Container.Transform.parent;
            _originPosition = Container.Transform.localPosition;
        }

        // PORTED_RVA: 0x4aab934
        public override void Dispose()
        {
            base.Dispose();
            Container.Transform.parent = _originParent;
            Container.Transform.localPosition = _originPosition;
        }

        // PORTED_RVA: 0x4aab988
        public MinePoolController()
        {
        }
    }
}
