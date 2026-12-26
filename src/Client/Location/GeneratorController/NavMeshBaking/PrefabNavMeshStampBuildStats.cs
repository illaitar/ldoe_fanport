// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PrefabNavMeshStampBuildStats
namespace Location.GeneratorController.NavMeshBaking
{
    public struct PrefabNavMeshStampBuildStats
    {
        public int prefabCount;
        public int stampCount;
        public int missingStampCount;
        public int sourceCount;

        // PORTED_RVA: 0x55a0108
        public override string ToString()
        {
            return string.Format("prefab stamps: {0}/{1}, missing stamp data: {2}, stamp sources: {3}", stampCount, prefabCount, missingStampCount, sourceCount);
        }
    }
}
