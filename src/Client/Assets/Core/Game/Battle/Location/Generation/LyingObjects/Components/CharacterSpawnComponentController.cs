// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CharacterSpawnComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class CharacterSpawnComponentController : LocationObjectModelComponentController<CharacterSpawnComponentDescription>
    {
        private string _locationCharacterUid;
        private readonly ComponentDataProcessor _componentDataProcessor;

        // PORTED_RVA: 0x4b09714
        public CharacterSpawnComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, CharacterSpawnComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _componentDataProcessor = new ComponentDataProcessor(_context.LocationModel, _locationObject);
            _locationCharacterUid = GetLocationCharacterUid();
        }

        // PORTED_RVA: 0x4b09860
        protected override void OnInit()
        {
            if (!_componentDataProcessor.IsValueAchieved(ComponentDescription.CharacterSpawnedData))
            {
                bool activated = _componentDataProcessor.IsValueAchieved(ComponentDescription.ActivationRequestData);
                Transform transform = _locationObjectContainer.GetTransform();
                CharacterModel character = _context.LocationModel.Characters.AddAvatar(
                    ComponentDescription.Avatar,
                    transform.position,
                    _context.LocationModel,
                    _context.Player,
                    transform.eulerAngles.y,
                    _locationCharacterUid);
                character.InitPosition();
                character.SetBehaviour(activated ? ComponentDescription.ActivationBehaviourId : ComponentDescription.InitBehaviourId);
                _componentDataProcessor.SetData(ComponentDescription.CharacterSpawnedData);
            }
            Attach();
        }

        // PORTED_RVA: 0x4b09a50
        private void Attach()
        {
            _locationObject.DataChanged += OnDataChanged;
        }

        // PORTED_RVA: 0x4b09ae0
        private void Detach()
        {
            _locationObject.DataChanged -= OnDataChanged;
        }

        // PORTED_RVA: 0x4b09b70
        private void OnDataChanged()
        {
            if (_componentDataProcessor.IsValueAchieved(ComponentDescription.CharacterActivatedData))
            {
                return;
            }
            if (!_componentDataProcessor.IsValueAchieved(ComponentDescription.ActivationRequestData))
            {
                return;
            }
            (bool found, CharacterModel character) = GetCharacter(_locationCharacterUid);
            if (found)
            {
                character.SetBehaviour(ComponentDescription.ActivationBehaviourId);
            }
            _componentDataProcessor.SetData(ComponentDescription.CharacterActivatedData);
        }

        // PORTED_RVA: 0x4b097f8
        private string GetLocationCharacterUid()
        {
            return string.Format("{0}:{1}:{2}", _locationObject.UId, ComponentDescription.Id, ComponentDescription.Avatar);
        }

        // PORTED_RVA: 0x4b09c14
        private (bool, CharacterModel) GetCharacter(string locationCharacterUid)
        {
            foreach (CharacterModel character in _context.LocationModel.Characters)
            {
                if (character.LocationCharacterId == locationCharacterUid)
                {
                    return (true, character);
                }
            }
            return (false, null);
        }

        // PORTED_RVA: 0x4b09f24
        protected override void OnDispose()
        {
            Detach();
        }
    }
}
