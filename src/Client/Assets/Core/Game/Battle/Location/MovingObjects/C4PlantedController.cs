// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.C4PlantedController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class C4PlantedController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Location.MovingObjects.C4PlantedContainer Container;

        // PORTED_RVA: 0x4ac65e4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::UnityEngine.Vector3 position, float rotation, global::UnityEngine.Vector3 ownerRotation)
        {
            ManagerInit(manager);
            Container.ModelGo.SetActive(true);
            CachedTransform.position = position;
            global::UnityEngine.Quaternion ownerRot = global::UnityEngine.Quaternion.Euler(ownerRotation);
            Container.RootTransform.eulerAngles = new global::UnityEngine.Vector3(90f, rotation + 180f, 0f);
            global::UnityEngine.Vector3 euler = (global::UnityEngine.Quaternion.Inverse(Container.RootTransform.rotation) * ownerRot).eulerAngles;
            if (euler.y < 90f || euler.y > 270f)
            {
                Container.RootTransform.eulerAngles = new global::UnityEngine.Vector3(90f, rotation, 0f);
            }
            Manager.SoundManager.PlaySound("sounds_weapons_c4_timer", CachedTransform);
        }

        // PORTED_RVA: 0x4ac68a0
        public void Play()
        {
            Container.Sfx.Stop();
            Container.ModelGo.SetActive(false);
            Manager.SoundManager.PlaySound("sounds_weapons_c4_impact", CachedTransform);
        }

        // PORTED_RVA: 0x4ac6954
        public C4PlantedController()
        {
        }
    }
}
