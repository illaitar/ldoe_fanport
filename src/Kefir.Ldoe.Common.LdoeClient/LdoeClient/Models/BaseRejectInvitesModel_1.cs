// PORTED_CLASS: LdoeClient.Models.BaseRejectInvitesModel`1
using System;
using System.Collections.Generic;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models
{
    public abstract class BaseRejectInvitesModel<T> : BaseInvitesModel<T>, IRejectInvitesModel<T>, IInvitesModel<T>, IListener
    {
        private readonly IDictionary<T, string> _rejectedInvitesStash = new Dictionary<T, string>();

        // PORTED_RVA: 0x7e7300c
        // PORTED_RVA: 0x7e730a8
        public event Action InviteRejected;

        // PORTED_RVA: 0x7e73340
        public IEnumerable<KeyValuePair<T, string>> RejectedInvitesStash => _rejectedInvitesStash;

        // PORTED_RVA: 0x7e73144
        public void ClearRejectedStash()
        {
            _rejectedInvitesStash.Clear();
        }

        // PORTED_RVA: 0x7e731d4
        public void RejectInvite(T invite, string reason)
        {
            if (!_rejectedInvitesStash.ContainsKey(invite))
            {
                _rejectedInvitesStash.Add(invite, reason);
            }

            InviteRejected?.Invoke();
        }

        // PORTED_RVA: 0x7e73348
        protected BaseRejectInvitesModel()
        {
        }
    }
}
