// PORTED_CLASS: LdoeClient.Models.Clan.ClanMemberModel
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.GlobalMap;
using LdoeClient.Models.OnlineMember;
using Models.Model.ClanMember;
using Models.Model.ClanRank;
using Models.Model.Tag;

namespace LdoeClient.Models.Clan
{
    public class ClanMemberModel : IClanMemberModel, IApartmentTaggedModel, IOnlineTaggedModel, ITaggedModel
    {
        private readonly IClanMember _clanMember;
        private readonly IExpBonusModel _expBonusModel;
        private readonly IClientTagModel _tagModel;
        private readonly IGlobalMapUserModel _globalMapMemberModel;
        private readonly ClanForeignApartmentModel _apartmentModel;
        private readonly IOnlineMemberModel _onlineMemberModel;

        // PORTED_RVA: 0x89cc578
        // PORTED_RVA: 0x89cc628
        public event Action<IClanMemberModel, IClanRankDescription, IClanRankDescription> RankChanged;

        // PORTED_RVA: 0x89cc6d8
        // PORTED_RVA: 0x89cc774
        public event Action OnlineChanged;

        // PORTED_RVA: 0x89cc810
        // PORTED_RVA: 0x89cc8ac
        public event Action InPartyChanged;

        // PORTED_RVA: 0x89cd51c
        public bool IsOnline => _onlineMemberModel.IsOnline;

        // PORTED_RVA: 0x89cd5c0
        public IClanMember ClanMember => _clanMember;

        // PORTED_RVA: 0x89cd5c8
        public IExpBonusModel ExpBonusModel => _expBonusModel;

        // PORTED_RVA: 0x89cd5d0
        public string Id => _clanMember.Id;

        // PORTED_RVA: 0x89cd670
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x89cd678
        public IGlobalMapUserModel GlobalMapUserModel => _globalMapMemberModel;

        // PORTED_RVA: 0x89cd680
        public IForeignApartmentModel ForeignApartmentModel => _apartmentModel;

        // PORTED_RVA: 0x89cd688
        public bool InParty => _clanMember.InParty;

        // PORTED_RVA: 0x89cd72c
        public int PartyMembersCount => _clanMember.PartyMembersCount;

        // PORTED_RVA: 0x89cc948
        public ClanMemberModel(IClanMember clanMember, ITimers timers, INow now, ITagDescription tagDescription, IOnlineMemberModel onlineMemberModel)
        {
            _clanMember = clanMember;
            _onlineMemberModel = onlineMemberModel;
            _expBonusModel = new ExpBonusModel(clanMember, timers, now);
            _tagModel = new ClanTagModel(_clanMember, tagDescription);
            _globalMapMemberModel = new ClanMemberGlobalMapModel(this, _tagModel);
            _apartmentModel = new ClanForeignApartmentModel(_clanMember);
        }

        // PORTED_RVA: 0x89ccae4
        public void AddListeners()
        {
            _expBonusModel.AddListeners();
            _clanMember.RankChanged += OnRankChanged;
            _tagModel.AddListener();
            _globalMapMemberModel.AddListener();
            _onlineMemberModel.AddListeners();
            _apartmentModel.AddListeners();
            _onlineMemberModel.OnlineChanged += OnOnlineChanged;
            _clanMember.InPartyUpdated += ClanMemberOnInPartyUpdated;
            _clanMember.PartyMembersCountUpdated += OnMembersCountUpdated;
        }

        // PORTED_RVA: 0x89ccfb0
        public void RemoveListeners()
        {
            _expBonusModel.RemoveListeners();
            _clanMember.RankChanged -= OnRankChanged;
            _tagModel.RemoveListener();
            _globalMapMemberModel.RemoveListener();
            _onlineMemberModel.RemoveListeners();
            _apartmentModel.RemoveListeners();
            _onlineMemberModel.OnlineChanged -= OnOnlineChanged;
            _clanMember.InPartyUpdated -= ClanMemberOnInPartyUpdated;
            _clanMember.PartyMembersCountUpdated -= OnMembersCountUpdated;
        }

        // PORTED_RVA: 0x89cd48c
        private void OnRankChanged(IClanMember clanMember, IClanRankDescription oldRank, IClanRankDescription newRank)
        {
            if (oldRank != newRank)
            {
                RankChanged?.Invoke(this, oldRank, newRank);
            }
        }

        // PORTED_RVA: 0x89cd4b8
        private void OnOnlineChanged(bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                OnlineChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89cd4e4
        private void ClanMemberOnInPartyUpdated(bool oldValue, bool newValue)
        {
            InPartyChanged?.Invoke();
        }

        // PORTED_RVA: 0x89cd500
        private void OnMembersCountUpdated(int _, int __)
        {
            InPartyChanged?.Invoke();
        }
    }
}
