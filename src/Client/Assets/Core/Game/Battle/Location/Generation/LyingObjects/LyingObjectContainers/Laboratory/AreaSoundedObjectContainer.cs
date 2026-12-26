// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.AreaSoundedObjectContainer
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween;
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class AreaSoundedObjectContainer : SoundedLyingObjectContainer
    {
        public bool AlwaysSounded;
        private bool _soundOn;

        // PORTED_RVA: 0x4b002c0
        public override void InitTrigger(bool state)
        {
            _soundOn = state;
        }

        // PORTED_RVA: 0x4b002c8
        public override void UpdateTrigger(bool state)
        {
            _soundOn = state;
            if (state)
            {
                PlayAnimation();
                return;
            }
            StopSound();
        }

        // PORTED_RVA: 0x4b0040c
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController controller = other.GetComponent<DoorTriggerController>();
            if (controller != null && controller.CharacterModel != null && controller.transform.parent.name.Contains("character") && (_soundOn || AlwaysSounded))
            {
                PlaySound();
            }
        }

        // PORTED_RVA: 0x4b00788
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController controller = other.GetComponent<DoorTriggerController>();
            if (controller != null && controller.CharacterModel != null && controller.transform.parent.name.Contains("character") && (!_soundOn || !AlwaysSounded))
            {
                StopSound();
            }
        }

        // PORTED_RVA: 0x4b00898
        public AreaSoundedObjectContainer()
        {
        }
    }
}
