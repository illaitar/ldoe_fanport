// PORTED_CLASS: Client.Auth.Storage.RetryingAuthTokenStore
using System;
using Framework.Core.Either;
using Framework.Legacy.Core.Awaiter;

namespace Client.Auth.Storage
{
    public sealed class RetryingAuthTokenStore : IAuthTokenStore
    {
        public const float InitialDelay = 5f;
        public const float MaxDelay = 60f;

        private readonly IAuthTokenStore _inner;
        private string _pending;
        private int _attempts;
        private float _now;
        private float _nextAttemptAt;
        private bool _inFlight;

        // PORTED_RVA: 0x5357a94
        // PORTED_RVA: 0x5357b30
        public event Action TokenPersisted;

        // PORTED_RVA: 0x5357bfc
        public bool HasPendingSave => _pending != null;

        // PORTED_RVA: 0x5357bcc
        public RetryingAuthTokenStore(IAuthTokenStore inner)
        {
            _inner = inner;
        }

        // PORTED_RVA: 0x5357c0c
        public IAwaiter<IEither<AuthTokenStoreFailure, string>> Get()
        {
            return _inner.Get();
        }

        // PORTED_RVA: 0x5357cac
        // PORTED_RVA: 0x5357f00
        public async IAwaiter<bool> Save(string token)
        {
            _pending = null;
            bool saved = await _inner.Save(token);
            if (!saved)
            {
                _pending = token;
                _attempts = 0;
                _nextAttemptAt = _now + InitialDelay;
            }

            return saved;
        }

        // PORTED_RVA: 0x5357d94
        public IAwaiter<bool> Delete()
        {
            _pending = null;
            return _inner.Delete();
        }

        // PORTED_RVA: 0x5357e48
        // PORTED_RVA: 0x535838c
        public async void Update(float now)
        {
            _now = now;
            if (_pending == null || _inFlight || now < _nextAttemptAt)
            {
                return;
            }

            string token = _pending;
            _inFlight = true;
            _attempts++;
            bool saved;
            try
            {
                saved = await _inner.Save(token);
            }
            catch (Exception)
            {
                saved = false;
            }
            finally
            {
                _inFlight = false;
            }

            if (!ReferenceEquals(_pending, token))
            {
                return;
            }

            if (saved)
            {
                _pending = null;
                TokenPersisted?.Invoke();
            }
            else
            {
                float delay = Math.Min((float)Math.Pow(2.0, _attempts) * InitialDelay, MaxDelay);
                _nextAttemptAt = delay + _now;
            }
        }
    }
}
