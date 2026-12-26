// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationControllerGenerator
namespace Assets.Core.Game.Battle.Location.Generation.LocationBunker
{
    public class BunkerLocationControllerGenerator
    {
        // PORTED_RVA: 0x4b689e0
        // PORTED_RVA: 0x4b689e8
        public global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationControllerGeneratorUsableObjects UsableObjects { get; private set; }

        // PORTED_RVA: 0x4b688c4
        public void Generate(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController)
        {
            UsableObjects = new BunkerLocationControllerGeneratorUsableObjects(bunkerLocationController);
        }

        // PORTED_RVA: 0x4b68970
        public void Dispose()
        {
            UsableObjects.Dispose();
        }

        // PORTED_RVA: 0x4b688bc
        public BunkerLocationControllerGenerator()
        {
        }
    }
}
