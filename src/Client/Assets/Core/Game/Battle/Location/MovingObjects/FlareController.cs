// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.FlareController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class FlareController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Location.MovingObjects.FlareContainer Container;

        // PORTED_RVA: 0x4ac6964
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            ManagerInit(manager);
        }

        // PORTED_RVA: 0x4ac696c
        public override void Dispose()
        {
            Container.Bullet.Stop();
            Container.HittingFire.Stop();
            Container.MissFire.Stop();
            Container.Hitting.Stop();
            base.Dispose();
        }

        // PORTED_RVA: 0x4ac69e8
        public FlareController()
        {
        }
    }
}
