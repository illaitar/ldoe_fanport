// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.LocationPartyAllDeadRequirementObserver
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class LocationPartyAllDeadRequirementObserver : RequirementObserver<LocationPartyAllDeadRequirement>
    {
        private readonly HashSet<CharacterModel> _characters = new HashSet<CharacterModel>();
        private LocationModel _location;

        // PORTED_RVA: 0x47b51cc
        public LocationPartyAllDeadRequirementObserver(IEntity entity, LocationPartyAllDeadRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b5280
        protected override void OnAttach()
        {
            if (_entity is not LocationModel location)
            {
                location = _entity.Context.Location;
            }
            _location = location;
            if (_location != null)
            {
                _location.PartyChanged += OnPartyChanged;
                _location.Characters.Created += OnCharacterCreated;
                _location.Characters.Removed += OnCharacterRemoved;
                RefreshCharacters();
            }
        }

        // PORTED_RVA: 0x47b5b8c
        protected override void OnDetach()
        {
            if (_location != null)
            {
                _location.PartyChanged -= OnPartyChanged;
                _location.Characters.Created -= OnCharacterCreated;
                _location.Characters.Removed -= OnCharacterRemoved;
            }
            ClearCharacters();
            _location = null;
        }

        // PORTED_RVA: 0x47b5ec4
        private void OnPartyChanged(string partyId, CharacterModel character)
        {
            if (partyId != _requirement.Party)
            {
                return;
            }
            RefreshCharacters();
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b5f44
        private void OnCharacterCreated(Characters.Characters characters, CharacterModel character)
        {
            if (!character.Parties.Contains(_requirement.Party))
            {
                return;
            }
            AttachCharacter(character);
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b60a4
        private void OnCharacterRemoved(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel character)
        {
            DetachCharacter(character);
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b61c4
        private void OnCharacterDied(CharacterModel character)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b54c0
        private void RefreshCharacters()
        {
            if (_location == null)
            {
                return;
            }
            HashSet<CharacterModel> partyCharacters = new HashSet<CharacterModel>();
            foreach (CharacterModel member in _location.GetParty(_requirement.Party))
            {
                partyCharacters.Add(member);
            }
            List<CharacterModel> toRemove = new List<CharacterModel>();
            foreach (CharacterModel character in _characters)
            {
                if (!partyCharacters.Contains(character))
                {
                    toRemove.Add(character);
                }
            }
            foreach (CharacterModel character in toRemove)
            {
                DetachCharacter(character);
            }
            foreach (CharacterModel character in partyCharacters)
            {
                AttachCharacter(character);
            }
        }

        // PORTED_RVA: 0x47b5fe4
        private void AttachCharacter(CharacterModel character)
        {
            if (_characters.Add(character))
            {
                character.Died += OnCharacterDied;
            }
        }

        // PORTED_RVA: 0x47b6104
        private void DetachCharacter(CharacterModel character)
        {
            if (_characters.Remove(character))
            {
                character.Died -= OnCharacterDied;
            }
        }

        // PORTED_RVA: 0x47b5d14
        private void ClearCharacters()
        {
            foreach (CharacterModel character in _characters)
            {
                character.Died -= OnCharacterDied;
            }
            _characters.Clear();
        }
    }
}
