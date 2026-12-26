// PORTED_CLASS: Models.Model.ClanMember.ClanMember
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.BattleDescription;
using Models.Model.ClanMembers;
using Models.Model.ClanRank;
using Models.Model.MapPoint;
using Models.Model.MapPointMember;
using Models.Model.MapTransport;

namespace Models.Model.ClanMember
{
    public class ClanMember : DescribedModel<ArrayProperty, IClanMembersDescription>, IClanMember, IDescribedModel<IClanMembersDescription>, IModel, IProperty, IIdentified, IDescribed<IClanMembersDescription>, IMapPointMember
    {
        private readonly StringProperty _tagName = new StringProperty("tag_name");
        private readonly LongProperty _tagIndex = new LongProperty("tag_index", 0L);
        private readonly ISelectedModel<IClanRankDescription> _rank;
        private readonly LongProperty _expBonus = new LongProperty("exp_bonus", 0L);
        private readonly LongProperty _onlineTs = new LongProperty("last_online", 0L);
        private readonly BoolProperty _isOnline = new BoolProperty("is_online", false);
        private readonly ReferenceProperty<IMapPointDescription> _currentPoint;
        private readonly ReferenceProperty<IMapPointDescription> _targetPoint;
        private readonly ReferenceProperty<IMapTransportDescription> _transport;
        private readonly LongProperty _mapStartTs = new LongProperty("map_start_ts", 0L);
        private readonly LongProperty _mapEndTs = new LongProperty("map_end_ts", 0L);
        private readonly ReferenceProperty<IBattleDescription> _battle;
        private readonly IntProperty _popularity = new IntProperty("popularity", 0);
        private readonly BoolProperty _isApartmentAvailable = new BoolProperty("is_apartment_available", false);
        private readonly IntProperty _keys = new IntProperty("keys", 0);
        private readonly IntProperty _coopTournamentScore = new IntProperty("coop_tournament_score", 0);
        private readonly BoolProperty _inParty = new BoolProperty("in_party", false);
        private readonly IntProperty _partyMembersCount = new IntProperty("party_members_count", 0);

        // PORTED_RVA: 0x8bd688c
        // PORTED_RVA: 0x8bd6928
        public event ClanMemberTagChanged TagChanged;

        // PORTED_RVA: 0x8bd69c4
        // PORTED_RVA: 0x8bd6a60
        public event ClanMemberRankChanged RankChanged;

        // PORTED_RVA: 0x8bd6afc
        // PORTED_RVA: 0x8bd6b98
        public event ClanMemberLongChanged ExpBonusChanged;

        // PORTED_RVA: 0x8bd6c34
        // PORTED_RVA: 0x8bd6cd0
        public event ClanMemberLongChanged OnlineTsChanged;

        // PORTED_RVA: 0x8bd6d6c
        // PORTED_RVA: 0x8bd6e08
        public event ClanMemberBoolChanged OnlineChanged;

        // PORTED_RVA: 0x8bd6ea4
        // PORTED_RVA: 0x8bd6f40
        public event ClanMemberIntChanged PopularityChanged;

        // PORTED_RVA: 0x8bd6fdc
        // PORTED_RVA: 0x8bd7078
        public event ClanMemberBoolChanged IsApartmentAvailableChanged;

        // PORTED_RVA: 0x8bd7114
        // PORTED_RVA: 0x8bd71b0
        public event Action MapInfoChanged;

        // PORTED_RVA: 0x8bd724c
        // PORTED_RVA: 0x8bd72fc
        public event Action<(int, int, string, long)> KeysUpdated;

        public event UpdatedHandler<int> CoopTournamentScoreUpdated
        {
            // PORTED_RVA: 0x8bd73ac
            add => _coopTournamentScore.Updated += value;
            // PORTED_RVA: 0x8bd7404
            remove => _coopTournamentScore.Updated -= value;
        }

        public event UpdatedHandler<bool> InPartyUpdated
        {
            // PORTED_RVA: 0x8bd745c
            add => _inParty.Updated += value;
            // PORTED_RVA: 0x8bd74b4
            remove => _inParty.Updated -= value;
        }

        public event UpdatedHandler<int> PartyMembersCountUpdated
        {
            // PORTED_RVA: 0x8bd750c
            add => _partyMembersCount.Updated += value;
            // PORTED_RVA: 0x8bd7564
            remove => _partyMembersCount.Updated -= value;
        }

        // PORTED_RVA: 0x8bd75bc
        public int Keys => _keys.Value;

        // PORTED_RVA: 0x8bd7604
        public int CoopTournamentScore => _coopTournamentScore.Value;

        // PORTED_RVA: 0x8bd79bc
        public string TagName => _tagName.Value;

        // PORTED_RVA: 0x8bd7a04
        public long TagIndex => _tagIndex.Value;

        // PORTED_RVA: 0x8bd7a4c
        public IClanRankDescription Rank => _rank.Value;

        // PORTED_RVA: 0x8bd7af0
        public long ExpBonus => _expBonus.Value;

        // PORTED_RVA: 0x8bd7b38
        public IMapPointDescription CurrentPoint => _currentPoint.Value;

        // PORTED_RVA: 0x8bd7b80
        public IMapPointDescription TargetPoint => _targetPoint.Value;

        // PORTED_RVA: 0x8bd7bc8
        public IMapTransportDescription Transport => _transport.Value;

        // PORTED_RVA: 0x8bd7c10
        public long MapStartTs => _mapStartTs.Value;

        // PORTED_RVA: 0x8bd7c58
        public long MapEndTs => _mapEndTs.Value;

        // PORTED_RVA: 0x8bd7ca0
        public IBattleDescription Battle => _battle.Value;

        // PORTED_RVA: 0x8bd7ce8
        public long OnlineTs => _onlineTs.Value;

        // PORTED_RVA: 0x8bd7d30
        public bool IsOnline => _isOnline.Value;

        // PORTED_RVA: 0x8bd7d78
        public int Popularity => _popularity.Value;

        // PORTED_RVA: 0x8bd7dc0
        public bool IsApartmentAvailable => _isApartmentAvailable.Value;

        // PORTED_RVA: 0x8bd7e08
        public bool InParty => _inParty.Value;

        // PORTED_RVA: 0x8bd7e50
        public int PartyMembersCount => _partyMembersCount.Value;

        // PORTED_RVA: 0x8bd4d28
        public ClanMember(string id, IEntity entity, IClanMembersDescription description)
            : base(entity, description, new ArrayProperty(id))
        {
            IReferences references = entity.Context.References;
            IReadOnlyCollection<IClanRankDescription> clanRanks = references.Get<IClanRankDescription>("clan_ranks");
            IReadOnlyCollection<IMapPointDescription> mapPoints = references.Get<IMapPointDescription>("map_points");
            IReadOnlyCollection<IMapTransportDescription> mapTransports = references.Get<IMapTransportDescription>("map_transports");
            IReadOnlyCollection<IBattleDescription> battles = references.Get<IBattleDescription>("battles");
            _rank = new SelectedModel<IClanRankDescription>("rank", _entity, clanRanks);
            _currentPoint = new ReferenceProperty<IMapPointDescription>("current_point", mapPoints);
            _targetPoint = new ReferenceProperty<IMapPointDescription>("target_point", mapPoints);
            _transport = new ReferenceProperty<IMapTransportDescription>("transport", mapTransports);
            _battle = new ReferenceProperty<IBattleDescription>("battle", battles);
            _data.AddProperty(_tagName);
            _data.AddProperty(_tagIndex);
            _data.AddProperty(_rank);
            _data.AddProperty(_expBonus);
            _data.AddProperty(_onlineTs);
            _data.AddProperty(_isOnline);
            _data.AddProperty(_currentPoint);
            _data.AddProperty(_targetPoint);
            _data.AddProperty(_transport);
            _data.AddProperty(_mapStartTs);
            _data.AddProperty(_mapEndTs);
            _data.AddProperty(_battle);
            _data.AddProperty(_popularity);
            _data.AddProperty(_isApartmentAvailable);
            _data.AddProperty(_keys);
            _data.AddProperty(_coopTournamentScore);
            _data.AddProperty(_inParty);
            _data.AddProperty(_partyMembersCount);
            _tagName.Updated += OnNameUpdated;
            _tagIndex.Updated += OnIndexChanged;
            _rank.ValueChanged += OnRankChanged;
            _expBonus.Updated += OnExpBonusChanged;
            _onlineTs.Updated += OnOnlineTsChanged;
            _isOnline.Updated += IsOnlineOnUpdated;
            _data.Updated += OnDataUpdated;
            _popularity.Updated += OnPopularityChanged;
            _isApartmentAvailable.Updated += OnIsApartmentAvailableUpdated;
            _keys.Updated += OnKeysUpdated;
        }

        // PORTED_RVA: 0x8bd764c
        private void OnDataUpdated()
        {
            CallMapInfoChanged();
        }

        // PORTED_RVA: 0x8bd7684
        private void OnRankChanged(ISelectedModel<IClanRankDescription> model, IClanRankDescription oldValue, IClanRankDescription value)
        {
            RankChanged?.Invoke(this, oldValue, value);
        }

        // PORTED_RVA: 0x8bd76a8
        private void OnIndexChanged(long oldValue, long newValue)
        {
            CallTagChanged(_tagName.Value, _tagName.Value, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7768
        private void OnNameUpdated(string oldValue, string newValue)
        {
            CallTagChanged(oldValue, newValue, _tagIndex.Value, _tagIndex.Value);
        }

        // PORTED_RVA: 0x8bd77f4
        private void OnExpBonusChanged(long oldValue, long newValue)
        {
            CallExpBonusChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd784c
        private void OnOnlineTsChanged(long oldValue, long newValue)
        {
            CallOnlineTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd78a4
        private void IsOnlineOnUpdated(bool oldValue, bool newValue)
        {
            CallIsOnlineChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7904
        private void OnPopularityChanged(int oldValue, int newValue)
        {
            CallPopularityChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd795c
        private void OnIsApartmentAvailableUpdated(bool oldValue, bool newValue)
        {
            CallIsApartmentAvailableChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7734
        private void CallTagChanged(string oldName, string newName, long oldIndex, long newIndex)
        {
            TagChanged?.Invoke(this, oldName, newName, oldIndex, newIndex);
        }

        // PORTED_RVA: 0x8bd7820
        private void CallExpBonusChanged(long oldValue, long newValue)
        {
            ExpBonusChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7878
        private void CallOnlineTsChanged(long oldValue, long newValue)
        {
            OnlineTsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd78d4
        private void CallIsOnlineChanged(bool oldValue, bool newValue)
        {
            OnlineChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7668
        private void CallMapInfoChanged()
        {
            MapInfoChanged?.Invoke();
        }

        // PORTED_RVA: 0x8bd7930
        private void CallPopularityChanged(int oldValue, int newValue)
        {
            PopularityChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd798c
        private void CallIsApartmentAvailableChanged(bool oldValue, bool newValue)
        {
            IsApartmentAvailableChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bd7e98
        private void OnKeysUpdated(int oldValue, int newValue)
        {
            KeysUpdated?.Invoke((oldValue, newValue, TagName, TagIndex));
        }
    }
}
