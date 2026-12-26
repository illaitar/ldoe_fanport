// PORTED_CLASS: LdoeClient.Models.BaseInvitesModel`1
using System;
using System.Collections.Generic;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models
{
    public abstract class BaseInvitesModel<T> : IInvitesModel<T>, IListener
    {
        private readonly List<T> _stash = new List<T>();

        // PORTED_RVA: 0x7e6d00c
        // PORTED_RVA: 0x7e6d0a8
        public event Action InviteAdded;

        protected abstract long RealInviteDuration { get; }

        // PORTED_RVA: 0x7e6d210
        public IEnumerable<T> StashedInvites => _stash;

        // PORTED_RVA: 0x7e6d218
        public long InviteDuration => RealInviteDuration - 4000L;

        public abstract void AddListener();

        public abstract void RemoveListener();

        // PORTED_RVA: 0x7e6d144
        public void ClearStash()
        {
            _stash.Clear();
        }

        // PORTED_RVA: 0x7e6d17c
        protected void OnInviteAdded(T invite)
        {
            _stash.Add(invite);
            InviteAdded?.Invoke();
        }

        // PORTED_RVA: 0x7e6d238
        protected BaseInvitesModel()
        {
        }
    }
}
