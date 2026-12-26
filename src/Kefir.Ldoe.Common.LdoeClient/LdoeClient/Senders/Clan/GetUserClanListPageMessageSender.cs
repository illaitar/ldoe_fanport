// PORTED_CLASS: LdoeClient.Senders.Clan.GetUserClanListPageMessageSender
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Clan
{
    public class GetUserClanListPageMessageSender : SingleMessageSender
    {
        private readonly IUserTempModel _userTempModel;
        private long _clanListCount;
        private long _clanListMax = 1L;

        public override bool CanSend
        {
            // PORTED_RVA: 0x8930804
            get
            {
                if (_userTempModel.ClanList == 0L)
                {
                    _clanListCount = 0L;
                }
                return !_isRequesting && _clanListCount < _clanListMax;
            }
        }

        // PORTED_RVA: 0x89301b8
        public GetUserClanListPageMessageSender(IUdpWrapper wrapper, IUserTempModel userTempModel)
            : base(wrapper)
        {
            _userTempModel = userTempModel;
            _userTempModel.Inited += OnInited;
            _userTempModel.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x893039c
        private void OnInited(bool obj)
        {
            _clanListMax = _userTempModel.ClanListMax;
        }

        // PORTED_RVA: 0x8930448
        private void OnUpdated()
        {
            _clanListCount = _userTempModel.ClanList;
        }

        // PORTED_RVA: 0x89304f4
        public void SendFirstPage(string languageId, ICallbacks callbacks)
        {
            ICallbacks proxy = CreateCallbacks(OnComplete, OnFail, callbacks);
            _wrapper.SendMessage(new GetUserClanListFirstPageMessage(languageId), proxy);
            _isRequesting = true;
            _clanListCount++;
        }

        // PORTED_RVA: 0x8930678
        public void SendListPage(string languageId, long index, ICallbacks callbacks)
        {
            ICallbacks proxy = CreateCallbacks(OnComplete, OnFail, callbacks);
            _wrapper.SendMessage(new GetUserClanListPageMessage(languageId, index), proxy);
            _isRequesting = true;
            _clanListCount++;
        }

        // PORTED_RVA: 0x89308d0
        protected virtual ICallbacks CreateCallbacks(Action<IValue> onComplete, Action<IValue> onFail, ICallbacks callbacks)
        {
            return new ProxyCallbacks(onComplete, onFail, callbacks);
        }
    }
}
