// PORTED_CLASS: Assets.Core.Any.SoundsEnvironment
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SoundsEnvironment : MonoBehaviour
    {
        public enum SoundEnvironmentZone
        {
            Default = 0,
            Winter = 1,
            Bunker = 2,
            Water = 3,
            DeepWater = 4,
            Wood = 5,
        }

        public SoundEnvironmentZone EnvironmentType;

        // PORTED_RVA: 0x532b220
        public void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null)
            {
                component.CharacterController.EnterSoundEnvironmentZone((int)EnvironmentType);
            }
        }

        // PORTED_RVA: 0x532b2d8
        public void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null)
            {
                component.CharacterController.ExitSoundEnvironmentZone((int)EnvironmentType);
            }
        }

        // PORTED_RVA: 0x532b390
        public SoundsEnvironment()
        {
        }
    }
}
