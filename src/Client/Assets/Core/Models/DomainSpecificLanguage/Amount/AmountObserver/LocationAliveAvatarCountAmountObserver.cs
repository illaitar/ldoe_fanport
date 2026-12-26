// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.LocationAliveAvatarCountAmountObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class LocationAliveAvatarCountAmountObserver : AmountObserver<LocationAliveAvatarCountAmount>
    {
        private readonly Characters.Characters _characters;

        // PORTED_RVA: 0x47f2d78
        public LocationAliveAvatarCountAmountObserver(IEntity entity, LocationAliveAvatarCountAmount amount)
            : base(entity, amount)
        {
            _characters = entity.Get<Characters.Characters>("characters");
        }

        // PORTED_RVA: 0x47f2e90
        public override void Attach()
        {
            _characters.Added += OnCharacterAdded;
            _characters.Removed += OnCharacterRemoved;
            foreach (CharacterModel character in _characters)
            {
                if (IsObserved(character))
                {
                    character.Died += OnCharacterDied;
                }
            }
        }

        // PORTED_RVA: 0x47f3254
        public override void Detach()
        {
            _characters.Added -= OnCharacterAdded;
            _characters.Removed -= OnCharacterRemoved;
            foreach (CharacterModel character in _characters)
            {
                character.Died -= OnCharacterDied;
            }
        }

        // PORTED_RVA: 0x47f3224
        private bool IsObserved(CharacterModel character)
        {
            return character.AvatarDescription.Id == _amount.Avatar;
        }

        // PORTED_RVA: 0x47f35d8
        private void OnCharacterAdded(IndexedCollection<CharacterModel, CharactersContext> characters, CharacterModel character)
        {
            if (IsObserved(character))
            {
                character.Died += OnCharacterDied;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x47f369c
        private void OnCharacterRemoved(IndexedCollection<CharacterModel, CharactersContext> characters, CharacterModel character)
        {
            if (IsObserved(character))
            {
                character.Died -= OnCharacterDied;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x47f3760
        private void OnCharacterDied(CharacterModel character)
        {
            CallChanged();
        }
    }
}
