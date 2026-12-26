// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.C4PlantedContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class C4PlantedContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform RootTransform;
        public global::UnityEngine.GameObject ModelGo;
        public global::UnityEngine.Transform SfxTransform;
        public global::Assets.Core.Any.SfxInstanceController Sfx;

        // PORTED_RVA: 0x4ac65dc
        public C4PlantedContainer()
        {
        }
    }
}
