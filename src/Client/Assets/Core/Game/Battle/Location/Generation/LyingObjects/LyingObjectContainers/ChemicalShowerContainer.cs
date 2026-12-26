// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ChemicalShowerContainer
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class ChemicalShowerContainer : LyingObjectContainer
    {
        [Space]
        public SfxController ChemicalShowerFx;
        public string ChemicalShowerSoundId;
        public List<ParticleSystem> PartSystems;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4aecdfc
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController controller = other.GetComponent<DoorTriggerController>();
            if (controller != null && controller.CharacterModel != null && controller.transform.parent.name.Contains("character"))
            {
                StartFX();
            }
        }

        // PORTED_RVA: 0x4aed10c
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController controller = other.GetComponent<DoorTriggerController>();
            if (controller != null && controller.CharacterModel != null && controller.transform.parent.name.Contains("character"))
            {
                StopFX();
            }
        }

        // PORTED_RVA: 0x4aeceb0
        private void StartFX()
        {
            for (int i = 0; i < PartSystems.Count; i++)
            {
                ParticleSystem.EmissionModule emission = PartSystems[i].emission;
                emission.enabled = true;
            }
            if (_sound == null)
            {
                _sound = ViewContext.SoundManager.PlaySound(ChemicalShowerSoundId, transform);
            }
        }

        // PORTED_RVA: 0x4aed1c0
        private void StopFX()
        {
            for (int i = 0; i < PartSystems.Count; i++)
            {
                ParticleSystem.EmissionModule emission = PartSystems[i].emission;
                emission.enabled = false;
            }
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4aed2b0
        public ChemicalShowerContainer()
        {
        }
    }
}
