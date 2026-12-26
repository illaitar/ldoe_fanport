// PORTED_CLASS: Assets.Core.Manager.Gpgs.GpgsAuthGate
namespace Assets.Core.Manager.Gpgs
{
    public sealed class GpgsAuthGate : global::Assets.Core.Manager.Gpgs.IGpgsAuthGate, global::System.IDisposable
    {
        private readonly global::Assets.Core.Manager.Gpgs.IGpgsClient _client;
        private readonly global::System.Collections.Generic.List<global::System.Action> _pending = new global::System.Collections.Generic.List<global::System.Action>();
        private bool _authenticating;
        private bool _disposed;

        // PORTED_RVA: 0x5897d28
        public bool IsAuthenticated => !_disposed && _client != null && _client.IsAuthenticated;

        // PORTED_RVA: 0x5891470
        public GpgsAuthGate(global::Assets.Core.Manager.Gpgs.IGpgsClient client)
        {
            _client = client;
        }

        // PORTED_RVA: 0x5897de0
        // PORTED_RVA: 0x58980f8
        public void Run(global::System.Action action)
        {
            if (action == null || _disposed || _client == null)
            {
                return;
            }

            _pending.Add(action);
            if (IsAuthenticated)
            {
                Drain();
                return;
            }

            if (_authenticating)
            {
                return;
            }

            _authenticating = true;
            _client.Authenticate(authenticated =>
            {
                _authenticating = false;
                if (_disposed || !authenticated || !IsAuthenticated)
                {
                    return;
                }

                Drain();
            });
        }

        // PORTED_RVA: 0x5898080
        public void Dispose()
        {
            _disposed = true;
            _pending.Clear();
        }

        // PORTED_RVA: 0x5897f94
        private void Drain()
        {
            global::System.Action[] array = _pending.ToArray();
            _pending.Clear();
            foreach (global::System.Action action in array)
            {
                if (_disposed)
                {
                    return;
                }

                action();
            }
        }
    }
}
