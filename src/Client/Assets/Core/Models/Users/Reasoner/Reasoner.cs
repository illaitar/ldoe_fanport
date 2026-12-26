// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.Reasoner
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;

namespace Assets.Core.Models.Users.Reasoner
{
    public class Reasoner : IReasoner, IEnumerable<string>, IEnumerable
    {
        private readonly SortedList<int, string> _reasons;
        private readonly Dictionary<string, IArguments> _reasonArguments;

        // PORTED_RVA: 0x608945c
        public bool HasReasons => _reasons.Count > 0;

        // PORTED_RVA: 0x60784c0
        public Reasoner()
        {
            _reasons = new SortedList<int, string>();
            _reasonArguments = new Dictionary<string, IArguments>();
        }

        // PORTED_RVA: 0x608912c
        public virtual void AddReason(int priority, string reasonId, IArguments arguments = null)
        {
            _reasons[priority] = reasonId;
            if (arguments != null)
            {
                _reasonArguments[reasonId] = arguments;
            }
        }

        // PORTED_RVA: 0x60891d8
        public void Clear()
        {
            _reasons.Clear();
            _reasonArguments.Clear();
        }

        // PORTED_RVA: 0x608924c
        public string GetPriorityReason()
        {
            if (_reasons.Count > 0)
            {
                return _reasons.Values[0];
            }
            return null;
        }

        // PORTED_RVA: 0x608933c
        public IArguments GetReasonArguments(string reasonId)
        {
            return _reasonArguments[reasonId];
        }

        // PORTED_RVA: 0x6089394
        public IEnumerator<string> GetEnumerator()
        {
            return _reasons.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x6089458
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
