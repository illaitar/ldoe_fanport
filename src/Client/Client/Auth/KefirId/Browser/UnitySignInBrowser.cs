// PORTED_CLASS: Client.Auth.KefirId.Browser.UnitySignInBrowser
using System;
using UnityEngine;

namespace Client.Auth.KefirId.Browser
{
    public sealed class UnitySignInBrowser : ISignInBrowser
    {
        private Action<string> _deepLinkReceived;
        private Action<bool> _focusChanged;

        // PORTED_RVA: 0x53c16d8
        // PORTED_RVA: 0x53c1810
        public event Action<string> DeepLinkReceived
        {
            add
            {
                Action<string> prev = _deepLinkReceived;
                _deepLinkReceived = (Action<string>)Delegate.Combine(prev, value);
                if (prev == null && _deepLinkReceived != null)
                    Application.deepLinkActivated += OnDeepLinkActivated;
            }
            remove
            {
                Action<string> prev = _deepLinkReceived;
                _deepLinkReceived = (Action<string>)Delegate.Remove(prev, value);
                if (prev != null && _deepLinkReceived == null)
                    Application.deepLinkActivated -= OnDeepLinkActivated;
            }
        }

        // PORTED_RVA: 0x53c1948
        // PORTED_RVA: 0x53c1a80
        public event Action<bool> FocusChanged
        {
            add
            {
                Action<bool> prev = _focusChanged;
                _focusChanged = (Action<bool>)Delegate.Combine(prev, value);
                if (prev == null && _focusChanged != null)
                    Application.focusChanged += OnFocusChanged;
            }
            remove
            {
                Action<bool> prev = _focusChanged;
                _focusChanged = (Action<bool>)Delegate.Remove(prev, value);
                if (prev != null && _focusChanged == null)
                    Application.focusChanged -= OnFocusChanged;
            }
        }

        // PORTED_RVA: 0x53c1bb8
        public void Open(string url)
        {
            Application.OpenURL(url);
        }

        // PORTED_RVA: 0x53c1c10
        private void OnDeepLinkActivated(string uri)
        {
            _deepLinkReceived?.Invoke(uri);
        }

        // PORTED_RVA: 0x53c1c2c
        private void OnFocusChanged(bool focused)
        {
            _focusChanged?.Invoke(focused);
        }

        // PORTED_RVA: 0x53c1c4c
        public UnitySignInBrowser()
        {
        }
    }
}
