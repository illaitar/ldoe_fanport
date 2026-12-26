// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputSessionSubscriptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public static class InputSessionSubscriptions
    {
        private sealed class Subscription : global::System.IDisposable
        {
            private global::System.Action _unsubscribe;

            // PORTED_RVA: 0x4a98d64
            public Subscription(global::System.Action unsubscribe)
            {
                _unsubscribe = unsubscribe;
            }

            // PORTED_RVA: 0x4a99010
            public void Dispose()
            {
                var unsubscribe = _unsubscribe;
                _unsubscribe = null;
                Subscriptions.Remove(this);
                unsubscribe?.Invoke();
            }
        }

        private static readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Game.Battle.InputModule.InputSessionSubscriptions.Subscription> Subscriptions;

        // PORTED_RVA: 0x4a990c4
        static InputSessionSubscriptions()
        {
            Subscriptions = new global::System.Collections.Generic.HashSet<global::Assets.Core.Game.Battle.InputModule.InputSessionSubscriptions.Subscription>();
        }

        // PORTED_RVA: 0x4a857ec
        public static global::System.IDisposable Register(global::System.Action unsubscribe)
        {
            var subscription = new Subscription(unsubscribe);
            Subscriptions.Add(subscription);
            return subscription;
        }

        // PORTED_RVA: 0x4a98d94
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetSubscriptions()
        {
            foreach (var subscription in new global::System.Collections.Generic.List<Subscription>(Subscriptions))
            {
                subscription.Dispose();
            }
        }
    }
}
