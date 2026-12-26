// PORTED_CLASS: Assets.Core.Models.Users.Reasoner.EmptyReasoner
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;

namespace Assets.Core.Models.Users.Reasoner
{
    public class EmptyReasoner : IReasoner, IEnumerable<string>, IEnumerable
    {
        // PORTED_RVA: 0x6089060
        public static EmptyReasoner Default = new EmptyReasoner();

        // PORTED_RVA: 0x6088fb4
        public bool HasReasons => false;

        // PORTED_RVA: 0x6088fbc
        private EmptyReasoner()
        {
        }

        // PORTED_RVA: 0x6088fc4
        public IEnumerator<string> GetEnumerator()
        {
            yield break;
        }

        // PORTED_RVA: 0x6089044
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x6089048
        public void AddReason(int priority, string reasonId, IArguments arguments = null)
        {
        }

        // PORTED_RVA: 0x608904c
        public void Clear()
        {
        }

        // PORTED_RVA: 0x6089050
        public string GetPriorityReason()
        {
            return null;
        }

        // PORTED_RVA: 0x6089058
        public IArguments GetReasonArguments(string reasonId)
        {
            return null;
        }
    }
}
