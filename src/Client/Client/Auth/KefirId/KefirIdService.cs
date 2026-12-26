// PORTED_CLASS: Client.Auth.KefirId.KefirIdService
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Manager;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId
{
    public sealed class KefirIdService : IKefirIdService
    {
        // PORTED_RVA: 0x5392058
        private static readonly TimeSpan SupersedeGrace = TimeSpan.FromSeconds(30.0);

        private readonly Dictionary<KefirIdProviderType, IKefirIdProvider> _providers = new Dictionary<KefirIdProviderType, IKefirIdProvider>();
        private readonly IKefirIdEndpointResolver _endpoints;
        private readonly Func<TimeSpan> _monotonicNow;
        private SimpleCancellationToken _pendingToken;
        private TimeSpan _pendingStartedAt;

        // PORTED_RVA: 0x5391838
        public IReadOnlyCollection<KefirIdProviderType> AvailableProviders => _providers.Keys;

        // PORTED_RVA: 0x5391888
        public bool SignInInProgress => IsInProgress(_monotonicNow());

        // PORTED_RVA: 0x539197c
        public KefirIdService(
            IEnumerable<KefirIdProviderInfo> providers,
            IKefirIdEndpointResolver endpoints,
            Func<TimeSpan> monotonicNow = null)
        {
            _endpoints = endpoints;
            _monotonicNow = monotonicNow ?? CreateStopwatchClock();
            foreach (KefirIdProviderInfo info in providers)
            {
                _providers[info.Type] = info.Provider;
            }
        }

        // PORTED_RVA: 0x5391d10
        // PORTED_RVA: 0x5391dec
        // PORTED_RVA: 0x53920d0
        private static Func<TimeSpan> CreateStopwatchClock()
        {
            Stopwatch sw = Stopwatch.StartNew();
            return () => sw.Elapsed;
        }

        // PORTED_RVA: 0x5391df4
        public IAwaiter<KefirIdEndpoint> ResolveEndpoint()
        {
            return _endpoints.Resolve();
        }

        // PORTED_RVA: 0x5391e94
        // PORTED_RVA: 0x53925f4
        // PORTED_RVA: 0x5392ee8
        public async IAwaiter<IEither<SignInFailure, string>> SignIn(KefirIdProviderType providerType)
        {
            if (!_providers.TryGetValue(providerType, out IKefirIdProvider provider))
                return new Left<SignInFailure, string>(
                    new SignInFailure.NotSupported(string.Format("no provider for {0}", providerType)));

            TimeSpan now = _monotonicNow();
            if (_pendingToken != null)
            {
                if (IsInProgress(now))
                {
                    CrashlyticsManager.LogCustom(string.Format("[kefirid] Sign-in for {0} rejected: previous attempt still in progress", providerType));
                    return new Left<SignInFailure, string>(new SignInFailure.AlreadyInProgress());
                }

                CrashlyticsManager.LogCustom(string.Format("[kefirid] Sign-in for {0} supersedes a stale attempt", providerType));
                _pendingToken.Cancel();
            }

            var token = new SimpleCancellationToken();
            _pendingToken = token;
            _pendingStartedAt = now;
            try
            {
                return await Run(provider, providerType, token);
            }
            finally
            {
                if (_pendingToken == token)
                    _pendingToken = null;
            }
        }

        // PORTED_RVA: 0x53918bc
        private bool IsInProgress(TimeSpan now)
        {
            return _pendingToken != null && (now - _pendingStartedAt) < SupersedeGrace;
        }

        // PORTED_RVA: 0x5391f70
        // PORTED_RVA: 0x53920e8
        // PORTED_RVA: 0x539259c
        private async IAwaiter<IEither<SignInFailure, string>> Run(
            IKefirIdProvider provider,
            KefirIdProviderType providerType,
            SimpleCancellationToken token)
        {
            var result = await provider.LogIn();
            if (token.IsCancelled)
                return new Left<SignInFailure, string>(new SignInFailure.Cancelled());
            return result;
        }
    }
}
