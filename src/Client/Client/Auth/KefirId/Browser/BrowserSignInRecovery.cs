// PORTED_CLASS: Client.Auth.KefirId.Browser.BrowserSignInRecovery
using System;
using System.Collections.Generic;
using Assets.Core.Helpers;

namespace Client.Auth.KefirId.Browser
{
    public sealed class BrowserSignInRecovery
    {
        private readonly KefirIdSignInState _signInState;

        // PORTED_RVA: 0x53c0438
        public BrowserSignInRecovery(KefirIdSignInState signInState)
        {
            _signInState = signInState;
        }

        // PORTED_RVA: 0x53c0468
        public string TryRecover(string url, TimeSpan stateLifetime)
        {
            if (string.IsNullOrEmpty(url))
                return null;
            try
            {
                Dictionary<string, string> urlParams = UrlHelpers.ParseUrlParams(url);
                if (!urlParams.TryGetValue(BrowserSignInFlow.IdTokenParam, out string rawIdToken) ||
                    !urlParams.TryGetValue(BrowserSignInFlow.StateParam, out string rawState))
                    return null;

                string state = Uri.UnescapeDataString(rawState);
                if (_signInState.Validate(state, stateLifetime) != SignInStateVerdict.Valid)
                    return null;

                string idToken = Uri.UnescapeDataString(rawIdToken);
                if (string.IsNullOrEmpty(idToken))
                    return null;

                KefirIdSignInState.MarkUsed(state);
                return idToken;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
