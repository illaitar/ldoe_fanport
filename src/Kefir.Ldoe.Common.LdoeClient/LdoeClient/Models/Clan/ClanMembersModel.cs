// PORTED_CLASS: LdoeClient.Models.Clan.ClanMembersModel
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Timers;
using Models.Model.ClanMember;
using Models.Model.ClanMembers;
using Models.Model.ClanRank;
using Models.Model.DictionaryModel;
using Models.Model.Tag;

namespace LdoeClient.Models.Clan
{
    public class ClanMembersModel : BaseUsersModel<IClanMemberModel>, IClanMembersModel, IBaseUsersModel<IClanMemberModel>, IEnumerable<IClanMemberModel>, IEnumerable
    {
        private readonly ITagDescription _tagDescription;
        private readonly IEntity _clanEntity;
        private readonly IClanMembers _members;
        private readonly ITimers _timers;
        private readonly INow _now;
        private readonly IClanMembersDescription _clanMembersDescription;
        private readonly IClanExpBonusModel _clanExpBonus;
        private readonly long _offlineDelay;
        private string _playerId;
        private IClanMemberModel _player;
        private IClanMemberModel _leader;
        private IClanMemberModel _rightHand;

        // PORTED_RVA: 0x89cdcd8
        // PORTED_RVA: 0x89cdd88
        public event Action<IClanRankDescription, IClanRankDescription> PlayerRankChanged;

        // PORTED_RVA: 0x89cde38
        // PORTED_RVA: 0x89cded4
        public event Action LeaderChanged;

        // PORTED_RVA: 0x89cdf70
        // PORTED_RVA: 0x89ce00c
        public event Action OnlineCountChanged;

        // PORTED_RVA: 0x89ce0a8
        // PORTED_RVA: 0x89ce158
        public event Action<IClanMemberModel, IClanRankDescription, IClanRankDescription> RankChanged;

        // PORTED_RVA: 0x89d122c
        public IClanExpBonusModel ExpBonusModel => _clanExpBonus;

        // PORTED_RVA: 0x89d1234
        public IClanMemberModel Player => _player;

        // PORTED_RVA: 0x89d123c
        public IClanMemberModel Leader => _leader;

        // PORTED_RVA: 0x89d1244
        public IClanMemberModel RightHand => _rightHand;

        // PORTED_RVA: 0x89d124c
        public bool CanKickAndAddMembers => _player != null && _player.ClanMember.Rank.ManageMembers;

        // PORTED_RVA: 0x89d13f0
        public bool CanEditSettings => _player != null && _player.ClanMember.Rank.ChangeSettings;

        // PORTED_RVA: 0x89d1594
        public bool CanLeaveClan => _clanMembersDescription.CheckLeave(_player.ClanMember.Rank);

        // PORTED_RVA: 0x89d1730
        public bool CanManageRequests => _player != null && _player.ClanMember.Rank.ManageRequests;

        // PORTED_RVA: 0x89d18d4
        public bool CanDeleteClan => _clanMembersDescription.CheckDelete(_clanEntity);

        // PORTED_RVA: 0x89d1980
        public bool IsFulled => MaxMembers == Count;

        // PORTED_RVA: 0x89d1a84
        public int OnlineCount => GetOnlineCount();

        // PORTED_RVA: 0x89d19e0
        public int MaxMembers => (int)_clanMembersDescription.Limit;

        // PORTED_RVA: 0x89cff78
        private bool CanChangeRank => _player.ClanMember.Rank.ChangeRank;

        // PORTED_RVA: 0x89ce208
        public ClanMembersModel(IEntity clanEntity, IClanMembers members, ITagDescription tagDescription, ITimers timers, INow now, IClanMembersDescription clanMembersDescription, IClanExpBonusModel clanExpBonus, long offlineDelay)
        {
            _clanEntity = clanEntity;
            _members = members;
            _tagDescription = tagDescription;
            _timers = timers;
            _now = now;
            _clanMembersDescription = clanMembersDescription;
            _clanExpBonus = clanExpBonus;
            _offlineDelay = offlineDelay;
        }

        // PORTED_RVA: 0x89ce308
        protected override void InnerInit()
        {
            foreach (var key in _members.Keys)
            {
                var member = CreateMember(_members[key]);
                _taggedDictionary.Add(member);
                if (_clanMembersDescription.LeaderRank.Id == member.ClanMember.Rank.Id)
                {
                    _leader = member;
                }
                if (member.ClanMember.Rank.Id == "rh")
                {
                    _rightHand = member;
                }
            }
            AddListeners();
            SetPlayer(_playerId);
        }

        // PORTED_RVA: 0x89cf2a4
        private void OnMemberRankChanged(IClanMemberModel member, IClanRankDescription oldRank, IClanRankDescription newRank)
        {
            if (newRank.Id == _clanMembersDescription.LeaderRank.Id)
            {
                _leader = member;
                LeaderChanged?.Invoke();
            }
            else if (newRank.Id == "rh")
            {
                _rightHand = member;
            }
            if (oldRank.Id == "rh" && _rightHand == member)
            {
                _rightHand = null;
            }
            RankChanged?.Invoke(member, oldRank, newRank);
        }

        // PORTED_RVA: 0x89cf5d4
        public void Whole(string playerId)
        {
            if (string.IsNullOrEmpty(_playerId))
            {
                _playerId = playerId;
            }
            Init();
            SetPlayer(_playerId);
        }

        // PORTED_RVA: 0x89cf08c
        private void SetPlayer(string memberId)
        {
            if (_player != null)
            {
                _player.RankChanged -= OnPlayerRankChanged;
            }
            _player = _taggedDictionary[memberId];
            _player.RankChanged += OnPlayerRankChanged;
        }

        // PORTED_RVA: 0x89cf658
        private void OnMemberAdded(IDictionaryModel<IClanMember> model, string key)
        {
            var member = CreateMember(_members[key]);
            OnAdded(member);
        }

        // PORTED_RVA: 0x89cf73c
        private void OnMemberRemoved(IDictionaryModel<IClanMember> model, string key)
        {
            var member = _taggedDictionary[key];
            RemoveMember(member);
            OnRemoved(member);
        }

        // PORTED_RVA: 0x89ceb88
        private IClanMemberModel CreateMember(IClanMember clanMember)
        {
            var onlineMemberModel = new ClanMemberOnlineModel(clanMember, _timers, _offlineDelay);
            var member = new ClanMemberModel(clanMember, _timers, _now, _tagDescription, onlineMemberModel);
            member.AddListeners();
            member.RankChanged += OnMemberRankChanged;
            member.OnlineChanged += OnOnlineCountChanged;
            _clanExpBonus.AddBonusModel(member.ExpBonusModel);
            return member;
        }

        // PORTED_RVA: 0x89cf824
        private void RemoveMember(IClanMemberModel member)
        {
            member.RemoveListeners();
            member.RankChanged -= OnMemberRankChanged;
            member.OnlineChanged -= OnOnlineCountChanged;
            _clanExpBonus.RemoveBonusModel(member.ExpBonusModel);
            if (member.ClanMember.Rank.Id == "rh")
            {
                _rightHand = null;
            }
        }

        // PORTED_RVA: 0x89cfcac
        public bool CanKickCurrentMemberByTag(string battleTag)
        {
            if (!TryGetValueByTag(battleTag, out var member) || !CanChangeRank)
            {
                return false;
            }
            return _clanMembersDescription.CheckChangeRank(_player.ClanMember.Rank, member.ClanMember.Rank);
        }

        // PORTED_RVA: 0x89d010c
        public bool CanManageCurrentRank(string rankId)
        {
            var rank = GetRankById(rankId);
            if (!CanChangeRank)
            {
                return false;
            }
            return _clanMembersDescription.CheckChangeRank(_player.ClanMember.Rank, rank);
        }

        // PORTED_RVA: 0x89d0528
        public bool CanSetNewRank(string rankId)
        {
            var rank = GetRankById(rankId);
            return _clanMembersDescription.CheckSetNewRank(_player.ClanMember.Rank, rank);
        }

        // PORTED_RVA: 0x89d06dc
        public bool IsPlayer(string clanMemberId)
        {
            return _player.Id == clanMemberId;
        }

        // PORTED_RVA: 0x89d078c
        public bool IsLeader(IClanMember clanMember)
        {
            return clanMember != null && _leader != null && clanMember.Id == _leader.Id;
        }

        // PORTED_RVA: 0x89d08cc
        public override void Clear()
        {
            RemoveListeners();
            foreach (var member in _taggedDictionary)
            {
                RemoveMember(member);
            }
            _playerId = string.Empty;
            _clanExpBonus.Clear();
            if (_player != null)
            {
                _player.RankChanged -= OnPlayerRankChanged;
            }
            _player = null;
            base.Clear();
        }

        // PORTED_RVA: 0x89d0eb0
        private void OnPlayerRankChanged(IClanMemberModel model, IClanRankDescription oldValue, IClanRankDescription value)
        {
            if (oldValue != value)
            {
                PlayerRankChanged?.Invoke(oldValue, value);
            }
        }

        // PORTED_RVA: 0x89d02dc
        private IClanRankDescription GetRankById(string rankId)
        {
            return _clanEntity.Context.References.Get<IClanRankDescription>("clan_ranks")[rankId];
        }

        // PORTED_RVA: 0x89ceefc
        private void AddListeners()
        {
            _members.Added += OnMemberAdded;
            _members.Removed += OnMemberRemoved;
        }

        // PORTED_RVA: 0x89d0d1c
        private void RemoveListeners()
        {
            _members.Added -= OnMemberAdded;
            _members.Removed -= OnMemberRemoved;
        }

        // PORTED_RVA: 0x89d0ee0
        private int GetOnlineCount()
        {
            int count = 0;
            foreach (var member in _taggedDictionary)
            {
                if (member.IsOnline)
                {
                    count++;
                }
            }
            return count;
        }

        // PORTED_RVA: 0x89d1210
        private void OnOnlineCountChanged()
        {
            OnlineCountChanged?.Invoke();
        }
    }
}
