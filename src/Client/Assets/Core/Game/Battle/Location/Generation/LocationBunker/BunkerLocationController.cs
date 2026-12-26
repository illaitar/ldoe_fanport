// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Battle.Location.Generation.LocationBunker
{
    public sealed class BunkerLocationController : global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController
    {
        // PORTED_RVA: 0x4b687c0
        // PORTED_RVA: 0x4b687c8
        public global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationControllerGenerator BunkerGenerator { get; private set; }

        // PORTED_RVA: 0x4b687d8
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> GenerateLocation()
        {
            BunkerGenerator = new BunkerLocationControllerGenerator();
            BunkerGenerator.Generate(this);
            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x4b68930
        public override void Dispose()
        {
            BunkerGenerator.Dispose();
            BunkerGenerator = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4b68984
        protected override void InitReflections(global::Assets.Core.Manager.GameManager manager)
        {
        }

        // PORTED_RVA: 0x4b68988
        public BunkerLocationController()
        {
        }
    }
}
