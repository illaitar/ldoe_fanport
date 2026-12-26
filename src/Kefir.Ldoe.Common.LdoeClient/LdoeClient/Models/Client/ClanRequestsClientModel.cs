// PORTED_CLASS: LdoeClient.Models.Client.ClanRequestsClientModel
using System;
using LdoeClient.Models.Clan;
using Models.Model.ClanRequest;
using Models.Model.DictionaryModel;

namespace LdoeClient.Models.Client
{
    public class ClanRequestsClientModel : IClanRequestsClientModel
    {
        private readonly IClanModel _clanModel;
        private long _lastShownTs;
        private int _count;

        // PORTED_RVA: 0x89c77b0
        // PORTED_RVA: 0x89c784c
        public event Action Updated;

        // PORTED_RVA: 0x89c7c1c
        private int GetNewRequestsCount
        {
            get
            {
                int count = 0;
                foreach (var key in _clanModel.FieldRequests.Keys)
                {
                    if (_clanModel.FieldRequests[key].Ts > _lastShownTs)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        // PORTED_RVA: 0x89c81ac
        public int Count => _count;

        // PORTED_RVA: 0x89c78e8
        public ClanRequestsClientModel(IClanModel clanModel, string showTsString)
        {
            _clanModel = clanModel;
            _lastShownTs = showTsString.Length > 0 ? long.Parse(showTsString) : 0L;
            _clanModel.FieldRequests.Added += OnAdded;
            _clanModel.FieldRequests.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x89c7bac
        public void Clear()
        {
            _count = 0;
            CallUpdate();
        }

        // PORTED_RVA: 0x89c7be8
        public void Whole()
        {
            _count = GetNewRequestsCount;
            CallUpdate();
        }

        // PORTED_RVA: 0x89c8134
        private void OnAdded(IDictionaryModel<IClanRequest> model, string key)
        {
            _count++;
            CallUpdate();
        }

        // PORTED_RVA: 0x89c815c
        private void OnRemoved(IDictionaryModel<IClanRequest> model, string key)
        {
            _count--;
            if (_count < 0)
            {
                _count = 0;
            }
            CallUpdate();
        }

        // PORTED_RVA: 0x89c8188
        public void SetShownTs(long shownTs)
        {
            _lastShownTs = shownTs;
            _count = 0;
            CallUpdate();
        }

        // PORTED_RVA: 0x89c7bcc
        private void CallUpdate()
        {
            Updated?.Invoke();
        }
    }
}
