// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween.EventGraveObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween
{
    public class EventGraveObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationSbyteDataItemObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshFilter GraveMeshFilter;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Mesh[] Skins;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject[] CandlesSfxPrefabs;
        private global::UnityEngine.GameObject _currentCandlesSfx;

        // PORTED_RVA: 0x4b017d4
        private void UpdateView(int amount)
        {
            GraveMeshFilter.sharedMesh = Skins[amount];
            if (_currentCandlesSfx != null)
            {
                Destroy(_currentCandlesSfx);
            }
            if (CandlesSfxPrefabs[amount] != null)
            {
                _currentCandlesSfx = Instantiate(CandlesSfxPrefabs[amount], RootTransform);
            }
        }

        // PORTED_RVA: 0x4b01948
        public void InitLocationSbyteDataItem(sbyte value)
        {
            UpdateView(value);
        }

        // PORTED_RVA: 0x4b01950
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
            UpdateView(newValue);
        }

        // PORTED_RVA: 0x4b01958
        public EventGraveObjectContainer()
        {
        }
    }
}
