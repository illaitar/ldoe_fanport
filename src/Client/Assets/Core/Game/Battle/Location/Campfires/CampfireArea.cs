// PORTED_CLASS: Assets.Core.Game.Battle.Location.Campfires.CampfireArea
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Characters;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Campfires
{
    public class CampfireArea : MonoBehaviour
    {
        public event Action<CharacterModel> OnEnterArea;
        public event Action<CharacterModel> OnLeaveArea;

        // PORTED_RVA: 0x4b82708
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && component.CharacterModel != null)
            {
                OnEnterArea?.Invoke(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4b827cc
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && component.CharacterModel != null)
            {
                OnLeaveArea?.Invoke(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4b82890
        public CampfireArea()
        {
        }
    }
}
