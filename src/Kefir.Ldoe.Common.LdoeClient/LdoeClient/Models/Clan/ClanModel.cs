// PORTED_CLASS: LdoeClient.Models.Clan.ClanModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.String;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Chat.ServerModels;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.GlobalMap;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.ClanChat;
using Models.Model.ClanJoin;
using Models.Model.ClanRequests;
using Models.Model.MapPoint;

namespace LdoeClient.Models.Clan
{
    public class ClanModel : IClanModel, IListener, IMapPointsGetter
    {
        private readonly HashSet<string> _clanBadWords;
        private readonly IClanEntity _entity;
        private readonly IBadWordsModel _badWordsModel;
        private readonly ClanBuffsModel _buffsModel;
        private readonly IChatMessagesModel _chatModel;
        private bool _isInited;

        // PORTED_RVA: 0x89d1a88
        // PORTED_RVA: 0x89d1b24
        public event Action DescriptionChanged;

        // PORTED_RVA: 0x89d1bc0
        // PORTED_RVA: 0x89d1c5c
        public event Action DayMessageChanged;

        // PORTED_RVA: 0x89d1cf8
        // PORTED_RVA: 0x89d1da8
        public event Action<bool> Inited;

        // PORTED_RVA: 0x89d241c
        public bool IsFirstInitPassed => _isInited;

        // PORTED_RVA: 0x89d2490
        public string Name => GetString("name").Value;

        // PORTED_RVA: 0x89d1fe8
        private IClanChat FieldClanChat => _entity.Chat;

        // PORTED_RVA: 0x89d2554
        public IClanJoinType FieldJoinType => _entity.JoinType;

        // PORTED_RVA: 0x89d25f8
        public string DescriptionByServer => FieldDescription.Value ?? string.Empty;

        // PORTED_RVA: 0x89d2708
        public string FilteredDescription => FilterText(DescriptionByServer);

        // PORTED_RVA: 0x89d2724
        public string FilteredName => FilterText(Name);

        // PORTED_RVA: 0x89d2740
        public IClanRequests FieldRequests => _entity.Requests;

        // PORTED_RVA: 0x89d27e4
        public string DayMessageByServer => FieldDayMessage.Value ?? string.Empty;

        // PORTED_RVA: 0x89d28f4
        public string FilteredDayMessage => FilterText(TextReplacer.FilterSpaces(DayMessageByServer));

        // PORTED_RVA: 0x89d2918
        // PORTED_RVA: 0x89d2920
        public string CurrentSelectedLanguage { get; set; }

        // PORTED_RVA: 0x89d2928
        public ClanBuffsModel BuffsModel => _buffsModel;

        // PORTED_RVA: 0x89d2930
        public IModels<IMapPoint> MapPoints => _entity.MapPoints;

        // PORTED_RVA: 0x89d26c0
        private IString FieldDescription => GetString("description");

        // PORTED_RVA: 0x89d28ac
        private IString FieldDayMessage => GetString("day_message");

        // PORTED_RVA: 0x89d29d4
        public IChatMessagesModel ChatModel => _chatModel;

        // PORTED_RVA: 0x89d1e58
        public ClanModel(IUpdater<IClanEntity> updater, IBadWordsModel badWordsModel, string clanRegion, HashSet<string> clanBadWords)
        {
            _entity = updater.Entity;
            _badWordsModel = badWordsModel;
            CurrentSelectedLanguage = clanRegion;
            _clanBadWords = clanBadWords;
            _buffsModel = new ClanBuffsModel(updater);
            _chatModel = new ClanChatMessagesModel(FieldClanChat);
        }

        // PORTED_RVA: 0x89d21f4
        public void Whole(bool isFirstWhole)
        {
            _isInited = true;
            Inited?.Invoke(isFirstWhole);
        }

        // PORTED_RVA: 0x89d221c
        public string FilterText(string text)
        {
            return _badWordsModel.Filter(text);
        }

        // PORTED_RVA: 0x89d22c4
        private void OnDescriptionChanged(IString model, string oldValue, string newValue)
        {
            DescriptionChanged?.Invoke();
        }

        // PORTED_RVA: 0x89d22e0
        private void OnDayMessageChanged(IString model, string oldValue, string newValue)
        {
            DayMessageChanged?.Invoke();
        }

        // PORTED_RVA: 0x89d22fc
        private IString GetString(string key)
        {
            return _entity.Strings[key];
        }

        // PORTED_RVA: 0x89d2424
        public bool IsBadWordName(string name)
        {
            return _clanBadWords.Contains(name.ToLower());
        }

        // PORTED_RVA: 0x89d29dc
        public void AddListener()
        {
            FieldDescription.StringChanged += OnDescriptionChanged;
            FieldDayMessage.StringChanged += OnDayMessageChanged;
            _buffsModel.AddListener();
        }

        // PORTED_RVA: 0x89d2b90
        public void RemoveListener()
        {
            FieldDescription.StringChanged -= OnDescriptionChanged;
            FieldDayMessage.StringChanged -= OnDayMessageChanged;
            _buffsModel.RemoveListener();
        }
    }
}
