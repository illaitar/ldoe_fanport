// PORTED_CLASS: LdoeClient.Models.Battle.WorldBattleCharacterModel
using LdoeClient.Models.Fields.Base;
using Models.Model.BattleCharacters;

namespace LdoeClient.Models.Battle
{
    public class WorldBattleCharacterModel : IWorldBattleCharacterModel, IListener
    {
        private readonly IBattleCharacter _character;
        private readonly TagModel _tagModel;
        private readonly IBadWordsModel _badWordsModel;

        public event WorldBattleCharacterTagChanged TagChanged;

        // PORTED_RVA: 0x8a19548
        public event WorldBattleCharacterClanChanged ClanChanged;

        // PORTED_RVA: 0x8a19680
        public event WorldBattleCharacterClanChanged PartyChanged;

        // PORTED_RVA: 0x8a197b8
        public string Id => _character.Id;

        // PORTED_RVA: 0x8a19858
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x8a19860
        public string ClanName => _character.ClanName;

        // PORTED_RVA: 0x8a19904
        public string FilteredClanName => _badWordsModel.Filter(_character.ClanName);

        // PORTED_RVA: 0x8a19a24
        public WorldBattleCharacterModel(IBattleCharacter character, IBadWordsModel badWordsModel)
        {
            _character = character;
            _tagModel = new TagModel(_character);
            _badWordsModel = badWordsModel;
        }

        // PORTED_RVA: 0x8a19acc
        private void OnTagChanged(string oldBattleTag, string newBattleTag)
        {
            TagChanged?.Invoke(this, oldBattleTag, newBattleTag);
        }

        // PORTED_RVA: 0x8a19af8
        private void OnClanNameChanged(IBattleCharacter battleCharacter, string oldValue, string newValue)
        {
            ClanChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8a19b1c
        private void OnPartyChanged(IBattleCharacter battleCharacter, string oldValue, string newValue)
        {
            PartyChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8a19b40
        public void AddListener()
        {
            _character.ClanNameChanged += OnClanNameChanged;
            _character.PartyIdChanged += OnPartyChanged;
            _tagModel.TagChanged += OnTagChanged;
            _tagModel.AddListener();
        }

        // PORTED_RVA: 0x8a19d44
        public void RemoveListener()
        {
            _character.ClanNameChanged -= OnClanNameChanged;
            _character.PartyIdChanged -= OnPartyChanged;
            _tagModel.TagChanged -= OnTagChanged;
            _tagModel.RemoveListener();
        }
    }
}
