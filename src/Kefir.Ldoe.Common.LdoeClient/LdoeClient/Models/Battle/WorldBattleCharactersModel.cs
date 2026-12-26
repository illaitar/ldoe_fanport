// PORTED_CLASS: LdoeClient.Models.Battle.WorldBattleCharactersModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Fields.Base;
using Models.Model.BattleCharacters;

namespace LdoeClient.Models.Battle
{
    public class WorldBattleCharactersModel : IWorldBattleCharactersModel, IListener, IEnumerable<IWorldBattleCharacterModel>, IEnumerable
    {
        private readonly IBattleCharacters _serverCharacters;
        private readonly IBadWordsModel _badWordsModel;
        private readonly IDictionary<string, IWorldBattleCharacterModel> _characters = new Dictionary<string, IWorldBattleCharacterModel>();

        // PORTED_RVA: 0x8a19f4c
        public event WorldBattleCharactersChangedHandler Added;

        // PORTED_RVA: 0x8a1a084
        public event WorldBattleCharactersChangedHandler Removed;

        // PORTED_RVA: 0x8a1ab48
        public IWorldBattleCharacterModel this[string id] => _characters.ContainsKey(id) ? _characters[id] : null;

        // PORTED_RVA: 0x8a01048
        public WorldBattleCharactersModel(IBattleCharacters serverCharacters, IBadWordsModel badWordsModel)
        {
            _serverCharacters = serverCharacters;
            _badWordsModel = badWordsModel;
        }

        // PORTED_RVA: 0x8a1a1bc
        public bool TryGetCharacter(string id, out IWorldBattleCharacterModel characterModel)
        {
            return _characters.TryGetValue(id, out characterModel);
        }

        // PORTED_RVA: 0x8a1a278
        public IWorldBattleCharacterModel GetCharacterByTag(string tag)
        {
            foreach (IWorldBattleCharacterModel character in _characters.Values)
            {
                if (character.TagModel.BattleTag == tag)
                {
                    return character;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8a1a6c0
        private void OnCharacterAdded(ICollectionModel<IBattleCharacter> model, IBattleCharacter item)
        {
            IWorldBattleCharacterModel character = CreateCharacter(item);
            character.AddListener();
            _characters.Add(character.Id, character);
            Added?.Invoke(character);
        }

        // PORTED_RVA: 0x8a1a8a4
        private void OnCharacterRemoved(ICollectionModel<IBattleCharacter> model, IBattleCharacter item)
        {
            IWorldBattleCharacterModel character = _characters[item.Id];
            character.RemoveListener();
            _characters.Remove(character.Id);
            Removed?.Invoke(character);
        }

        // PORTED_RVA: 0x8a018bc
        public void AddListener()
        {
            foreach (IBattleCharacter character in _serverCharacters)
            {
                if (!_characters.ContainsKey(character.Id))
                {
                    IWorldBattleCharacterModel model = CreateCharacter(character);
                    _characters.Add(model.Id, model);
                }
            }
            _serverCharacters.Added += OnCharacterAdded;
            _serverCharacters.Removed += OnCharacterRemoved;
            List<string> toRemove = new List<string>();
            foreach (IWorldBattleCharacterModel character in _characters.Values)
            {
                if (_serverCharacters.Contains(character.Id))
                {
                    character.AddListener();
                }
                else
                {
                    toRemove.Add(character.Id);
                }
            }
            foreach (string id in toRemove)
            {
                _characters.Remove(id);
            }
        }

        // PORTED_RVA: 0x8a0275c
        public void RemoveListener()
        {
            _serverCharacters.Added -= OnCharacterAdded;
            _serverCharacters.Removed -= OnCharacterRemoved;
            foreach (IWorldBattleCharacterModel character in _characters.Values)
            {
                character.RemoveListener();
            }
        }

        // PORTED_RVA: 0x8a1ac78
        protected virtual IWorldBattleCharacterModel CreateCharacter(IBattleCharacter character)
        {
            return new WorldBattleCharacterModel(character, _badWordsModel);
        }

        // PORTED_RVA: 0x8a1ace4
        public IEnumerator<IWorldBattleCharacterModel> GetEnumerator()
        {
            return _characters.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a1adfc
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
