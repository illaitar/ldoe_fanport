// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallTitleModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallTitleModel : IStallTitleModel
    {
        private readonly IField<string> _titleField;
        private readonly IField<long> _titleCooldownField;
        private readonly INow _now;
        private readonly IBadWordsModel _badWordsModel;

        // PORTED_RVA: 0x8a294cc
        public event Action TitleChanged;

        // PORTED_RVA: 0x8a29604
        public event Action TitleCooldownChanged;

        // PORTED_RVA: 0x8a2977c
        public string Title => _titleField.Value;

        // PORTED_RVA: 0x8a29820
        public string FilteredTitle => _badWordsModel.Filter(Title);

        // PORTED_RVA: 0x8a298d0
        public long TitleChangeCooldownTs => _titleCooldownField.Value;

        // PORTED_RVA: 0x8a29974
        public bool IsTitleEditEnabled => TitleChangeCooldownTs <= _now.Get;

        // PORTED_RVA: 0x8a2677c
        public StallTitleModel(IUpdater<IBattleWorldEntity> updater, IStall stall, INow now, IBadWordsModel badWordsModel)
        {
            _titleField = new GenericField<IStall, string>(
                updater,
                handler => stall.TitleChanged += handler,
                handler => stall.TitleChanged -= handler,
                () => stall.Title);
            _titleCooldownField = new GenericField<IStall, long>(
                updater,
                handler => stall.TitleCooldownTsChanged += handler,
                handler => stall.TitleCooldownTsChanged -= handler,
                () => stall.TitleCooldownTs);
            _now = now;
            _badWordsModel = badWordsModel;
        }

        // PORTED_RVA: 0x8a29744
        private void OnTitleChange(string entityid, string oldvalue, string newvalue)
        {
            TitleChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a29760
        private void OnTitleCooldownChange(string entityid, long oldvalue, long newvalue)
        {
            TitleCooldownChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a27340
        public void AddListener()
        {
            _titleField.AddListener();
            _titleCooldownField.AddListener();
            _titleField.ValueChanged += OnTitleChange;
            _titleCooldownField.ValueChanged += OnTitleCooldownChange;
        }

        // PORTED_RVA: 0x8a27a68
        public void RemoveListener()
        {
            _titleField.RemoveListener();
            _titleCooldownField.RemoveListener();
            _titleField.ValueChanged -= OnTitleChange;
            _titleCooldownField.ValueChanged -= OnTitleCooldownChange;
        }
    }
}
