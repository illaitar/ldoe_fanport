// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.Intent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers
{
    public class Intent
    {
        private static int _counter;

        // PORTED_RVA: 0x4bdda70
        public int Id { get; }

        // PORTED_RVA: 0x4bdda78
        public global::Assets.Core.Game.Battle.Character.Dissolvers.IntentEnum IntentType { get; }

        // PORTED_RVA: 0x4bdda80
        public global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData Data { get; }

        // PORTED_RVA: 0x4bdca08
        public Intent(global::Assets.Core.Game.Battle.Character.Dissolvers.IntentEnum intentType, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
        {
            Data = data;
            Id = ++_counter;
            IntentType = intentType;
        }

        // PORTED_RVA: 0x4bdda88
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _counter = 0;
        }
    }
}
