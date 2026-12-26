// PORTED_CLASS: Assets.Core.Models.Users.HidingObjects
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Characters;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    public class HidingObjects
    {
        private readonly Dictionary<string, int> _masks = new Dictionary<string, int>();
        private readonly LocationModel _location;
        private int _maskMax = int.MinValue;
        private int? _currentMask;

        // PORTED_RVA: 0x5f74034
        public HidingObjects(LocationModel location, IDictionary<string, object> initNode)
        {
            _location = location;
        }

        // PORTED_RVA: 0x5f740d8
        public void RegisterCharacterEnter(string locationObjectId, CharacterModel character)
        {
            (int mask, bool isNew) = GetObjectMask(locationObjectId);
            if (isNew)
            {
                _masks[locationObjectId] = mask;
            }
            character.HidingObjectsDataInstance.RegisterHidingObjectEnter(locationObjectId);
            character.HidingObjectsDataInstance.Mask = RecalculateCharacterMask(character.HidingObjectsDataInstance.HidingObjects);
        }

        // PORTED_RVA: 0x5f74410
        public void RegisterCharacterExit(string locationObjectId, CharacterModel character)
        {
            (int mask, bool isNew) = GetObjectMask(locationObjectId);
            if (isNew)
            {
                _masks[locationObjectId] = mask;
            }
            character.HidingObjectsDataInstance.RegisterHidingObjectExit(locationObjectId);
            character.HidingObjectsDataInstance.Mask = RecalculateCharacterMask(character.HidingObjectsDataInstance.HidingObjects);
        }

        // PORTED_RVA: 0x5f7418c
        private (int, bool) GetObjectMask(string objectId)
        {
            bool found = _masks.TryGetValue(objectId, out int mask);
            if (!found)
            {
                if (!_currentMask.HasValue)
                {
                    mask = 1;
                }
                else
                {
                    mask = _currentMask.Value < _maskMax ? _currentMask.Value << 1 : _currentMask.Value;
                }
            }
            return (mask, !found);
        }

        // PORTED_RVA: 0x5f742ac
        private int RecalculateCharacterMask(Dictionary<string, int> hidingObjects)
        {
            int mask = 0;
            foreach (KeyValuePair<string, int> kvp in hidingObjects)
            {
                if (kvp.Value > 0)
                {
                    (int objectMask, _) = GetObjectMask(kvp.Key);
                    mask += objectMask;
                }
            }
            return mask;
        }

        // PORTED_RVA: 0x5f744c4
        public IEnumerable<CharacterModel> GetCharactersCollection(int charactersCount, float radius)
        {
            CharacterModel playerCharacter = _location.Context.Player.Character;
            Vector3 playerPosition = playerCharacter.Position;
            yield return playerCharacter;
            charactersCount--;
            if (charactersCount <= 0)
            {
                yield break;
            }
            foreach (CharacterModel character in _location.Characters)
            {
                if ((playerPosition - character.Position).sqrMagnitude <= radius)
                {
                    yield return character;
                    charactersCount--;
                }
                if (charactersCount <= 0)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5f74598
        public void GetCharactersCollection(int charactersCount, float radius, List<CharacterModel> result)
        {
            result.Clear();
            if (charactersCount <= 0)
            {
                return;
            }
            CharacterModel playerCharacter = _location.Context.Player.Character;
            Vector3 playerPosition = playerCharacter.Position;
            result.Add(playerCharacter);
            charactersCount--;
            if (charactersCount == 0)
            {
                return;
            }
            foreach (CharacterModel character in _location.Characters)
            {
                if ((playerPosition - character.Position).sqrMagnitude <= radius)
                {
                    result.Add(character);
                    charactersCount--;
                }
                if (charactersCount <= 0)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5f749bc
        public void Dispose()
        {
            foreach (CharacterModel character in _location.Characters)
            {
                character.HidingObjectsDataInstance.Dispose();
            }
            _location.Context.Player.Character.HidingObjectsDataInstance.Dispose();
        }
    }
}
