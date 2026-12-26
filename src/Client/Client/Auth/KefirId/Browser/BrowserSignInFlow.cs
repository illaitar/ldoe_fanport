// PORTED_CLASS: Client.Auth.KefirId.Browser.BrowserSignInFlow
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Client.Auth.KefirId.Browser
{
    public sealed class BrowserSignInFlow
    {
        public const string IdTokenParam = "id_token";
        public const string StateParam = "state";
        private const string ResponseType = "id_token";
        private const string ResponseMode = "query";

        private readonly KefirIdSignInState _signInState;
        private readonly ISignInBrowser _browser;
        private readonly Func<TimeSpan, IAwaiter<Unit>> _delay;
        private readonly Random _nonce = new Random();
        private Awaiter<IEither<SignInFailure, string>> _pending;
        private KefirIdBrowserSettings _activeSettings;
        private string _issuedState;
        private KefirIdProviderType _activeProviderType;
        private bool _focused = true;
        private bool _focusLost;

        // PORTED_RVA: 0x53becac
        public BrowserSignInFlow(
            KefirIdSignInState signInState,
            ISignInBrowser browser,
            Func<TimeSpan, IAwaiter<Unit>> delay)
        {
            _signInState = signInState;
            _browser = browser;
            _delay = delay;
        }

        // PORTED_RVA: 0x53be9a8
        public IAwaiter<IEither<SignInFailure, string>> Start(
            KefirIdProviderType providerType,
            KefirIdBrowserSettings settings,
            string nickname)
        {
            string state = _signInState.Issue();
            string url = BuildUrl(settings, state, nickname);

            Awaiter<IEither<SignInFailure, string>> previous = _pending;
            if (previous == null)
                Subscribe();

            var next = new Awaiter<IEither<SignInFailure, string>>();
            _pending = next;
            _activeSettings = settings;
            _issuedState = state;
            _activeProviderType = providerType;
            _focusLost = false;

            CrashlyticsManager.LogCustom(string.Format("[browser] Kefir ID sign-in opened provider={0}", providerType));
            _browser.Open(url);

            if (previous != null)
                previous.Complete(new Left<SignInFailure, string>(new SignInFailure.Cancelled()));

            return next;
        }

        // PORTED_RVA: 0x53bf2f0
        private void OnDeepLinkReceived(string uri)
        {
            if (_pending == null)
                return;
            if (!TryParseParams(uri, out Dictionary<string, string> urlParams))
                return;

            bool hasIdToken = urlParams.TryGetValue(IdTokenParam, out string rawIdToken);
            bool hasState = urlParams.TryGetValue(StateParam, out string rawState);
            if (!hasIdToken && !hasState)
                return;

            if (!hasIdToken || !hasState)
            {
                ReportUnexpectedRedirect(string.Format("Redirect misses id_token or state: id_token={0} state={1}", hasIdToken, hasState));
                CompleteInvalid("Redirect misses id_token or state");
                return;
            }

            string state = Uri.UnescapeDataString(rawState);
            if (state != _issuedState)
                return;

            SignInStateVerdict verdict = _signInState.Validate(state, _activeSettings.StateLifetime);
            if (verdict == SignInStateVerdict.Valid)
            {
                string idToken = Uri.UnescapeDataString(rawIdToken);
                if (string.IsNullOrEmpty(idToken))
                {
                    ReportUnexpectedRedirect("Redirect carries an empty id_token");
                    CompleteInvalid("Redirect carries an empty id_token");
                    return;
                }

                KefirIdSignInState.MarkUsed(state);
                CrashlyticsManager.LogCustom(string.Format("[browser] Kefir ID sign-in returned a jwt provider={0}", _activeProviderType));
                Complete(new Right<SignInFailure, string>(idToken));
                return;
            }

            if (verdict == SignInStateVerdict.Malformed || verdict == SignInStateVerdict.ForeignDevice)
            {
                ReportUnexpectedRedirect(string.Format("State check failed: {0}", verdict));
            }
            CompleteInvalid(string.Format("State check failed: {0}", verdict));
        }

        // PORTED_RVA: 0x53bfc54
        // PORTED_RVA: 0x53bfeb8
        // PORTED_RVA: 0x53c042c
        private async void OnFocusChanged(bool focused)
        {
            _focused = focused;
            if (_pending == null)
                return;
            if (!focused)
            {
                _focusLost = true;
                return;
            }
            if (!_focusLost)
                return;

            Awaiter<IEither<SignInFailure, string>> pending = _pending;
            await _delay(_activeSettings.ReturnGrace);
            if (_pending == pending && _focused)
            {
                CrashlyticsManager.LogCustom(string.Format("[browser] Returned without a deeplink, sign-in cancelled provider={0}", _activeProviderType));
                Complete(new Left<SignInFailure, string>(new SignInFailure.Cancelled()));
            }
        }

        // PORTED_RVA: 0x53bf870
        private void CompleteInvalid(string message)
        {
            CrashlyticsManager.LogCustom(string.Format("[browser] Redirect rejected provider={0}: {1}", _activeProviderType, message));
            Complete(new Left<SignInFailure, string>(new SignInFailure.InvalidRedirect(message)));
        }

        // PORTED_RVA: 0x53bf74c
        private static void ReportUnexpectedRedirect(string message)
        {
            CrashlyticsManager.LogCustom("[browser] Unexpected redirect: " + message);
            CrashlyticsManager.LogException(
                new FirstCustomException("[KefirIdBrowser] Unexpected Kefir ID redirect", new StackTrace().ToString()));
        }

        // PORTED_RVA: 0x53bfbc0
        private void Complete(IEither<SignInFailure, string> result)
        {
            Awaiter<IEither<SignInFailure, string>> pending = _pending;
            _pending = null;
            _activeSettings = null;
            _issuedState = null;
            Unsubscribe();
            pending.Complete(result);
        }

        // PORTED_RVA: 0x53bf14c
        private void Subscribe()
        {
            _browser.DeepLinkReceived += OnDeepLinkReceived;
            _browser.FocusChanged += OnFocusChanged;
        }

        // PORTED_RVA: 0x53bfd10
        private void Unsubscribe()
        {
            _browser.DeepLinkReceived -= OnDeepLinkReceived;
            _browser.FocusChanged -= OnFocusChanged;
        }

        // PORTED_RVA: 0x53bee14
        private string BuildUrl(KefirIdBrowserSettings settings, string state, string nickname)
        {
            var query = new Dictionary<string, string>();
            query["response_type"] = ResponseType;
            if (!string.IsNullOrEmpty(settings.ClientId))
                query["client_id"] = settings.ClientId;
            if (!string.IsNullOrEmpty(settings.RedirectUri))
                query["redirect_uri"] = settings.RedirectUri;
            query["response_mode"] = ResponseMode;
            if (!string.IsNullOrEmpty(settings.Scope))
                query["scope"] = settings.Scope;
            query[StateParam] = state;
            query["nonce"] = _nonce.Next().ToString();

            string url = Uri.EscapeUriString(UrlHelpers.AppendUrlParams(settings.UrlTemplate, query));
            if (settings.Scope != null && settings.Scope.Contains("profile") && !string.IsNullOrEmpty(nickname))
            {
                string clamped = KefirIdNickname.Clamp(nickname);
                url = url + "#nickname=" + Uri.EscapeDataString(clamped);
            }
            return url;
        }

        // PORTED_RVA: 0x53bf694
        private static bool TryParseParams(string uri, out Dictionary<string, string> urlParams)
        {
            try
            {
                urlParams = UrlHelpers.ParseUrlParams(uri);
                return true;
            }
            catch (Exception)
            {
                urlParams = null;
                return false;
            }
        }
    }
}
