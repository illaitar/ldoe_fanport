// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.UndergroundHouseContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class UndergroundHouseContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.PlacerLocationObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform[] InsertObjectPlaces;

        // PORTED_RVA: 0x4af1af8
        public global::UnityEngine.Transform[] InsertPlaces => InsertObjectPlaces;

        // PORTED_RVA: 0x4af1b00
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
            global::Assets.Core.Game.Battle.BattleController battleController = (global::Assets.Core.Game.Battle.BattleController)viewContext.SceneController;
            global::UnityEngine.Vector3 position = transform.position;
            for (int i = 0; i < ResourceCheckers.Length; i++)
            {
                global::UnityEngine.Bounds bounds = ResourceCheckers[i].bounds;
                foreach (global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk in battleController.LocationController.Chunks)
                {
                    if (chunk.Bounds.Intersects(bounds))
                    {
                        float width = bounds.size.x * 2f;
                        float height = bounds.size.z * 2f;
                        chunk.ChunkTerrain.FlexGrass(new global::UnityEngine.Rect(position.x - width * 0.5f, position.z - height * 0.5f, width, height), true);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4af1e6c
        public UndergroundHouseContainer()
        {
        }
    }
}
