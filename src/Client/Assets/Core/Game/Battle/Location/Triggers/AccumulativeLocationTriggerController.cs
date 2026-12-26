// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.AccumulativeLocationTriggerController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class AccumulativeLocationTriggerController : LocationTriggerController
    {
        private List<CharacterModel> _characters;

        // PORTED_RVA: 0x4abf020
        public List<CharacterModel> Characters => _characters;

        // PORTED_RVA: 0x4abf028
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _characters = new List<CharacterModel>();
        }

        // PORTED_RVA: 0x4abf3b4
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && !_characters.Contains(component.CharacterModel))
            {
                _characters.Add(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4abf4fc
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null)
            {
                _characters.Remove(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4abf5c8
        public override bool CheckUse(CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4abf5d0
        public override void Dispose()
        {
            _characters.Clear();
        }

        // PORTED_RVA: 0x4abf640
        public AccumulativeLocationTriggerController()
        {
        }
    }
}
