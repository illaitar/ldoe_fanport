// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas.XmassToysGrades
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas
{
    [global::System.Serializable]
    public struct XmassToysGrades
    {
        public string Name;
        public int SlotNumber;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> Places;

        // PORTED_RVA: 0x4af32ec
        public XmassToysGrades(string name, int slotNumber, global::System.Collections.Generic.List<global::UnityEngine.GameObject> places)
        {
            Name = name;
            SlotNumber = slotNumber;
            Places = places;
        }
    }
}
