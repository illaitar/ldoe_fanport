// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerScopeKinds
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerScopeKinds
    {
        public const string Tokens = "caller, location, global";

        // PORTED_RVA: 0x5f0d2bc
        public static bool TryParse(string token, out ProducerScopeKind kind)
        {
            if (token == "caller")
            {
                kind = ProducerScopeKind.Caller;
                return true;
            }
            if (token == "location")
            {
                kind = ProducerScopeKind.Location;
                return true;
            }
            if (token == "global")
            {
                kind = ProducerScopeKind.Global;
                return true;
            }

            kind = default;
            return false;
        }
    }
}
