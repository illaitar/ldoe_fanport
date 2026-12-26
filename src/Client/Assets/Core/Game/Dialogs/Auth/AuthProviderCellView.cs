// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.AuthProviderCellView
using System;
using Assets.Core.Game.UI.State;
using Client.Auth.KefirId;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Auth
{
    public sealed class AuthProviderCellView : MonoBehaviour
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private StateGroup _state;

        // PORTED_RVA: 0x52cdf0c
        // PORTED_RVA: 0x52cdfbc
        public event Action<KefirIdProviderType> Clicked;

        // PORTED_RVA: 0x52cdefc
        // PORTED_RVA: 0x52cdf04
        public KefirIdProviderType ProviderType { get; private set; }

        // PORTED_RVA: 0x52ce06c
        public void Setup(KefirIdProviderType type)
        {
            ProviderType = type;
            name = type.ToString();
            _state.SetState(type.ToString());
            _button.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x52ce18c
        public void Click()
        {
            _button.onClick.Invoke();
        }

        // PORTED_RVA: 0x52ce1b0
        public void Dispose()
        {
            _button.onClick.RemoveListener(OnClick);
            Clicked = null;
        }

        // PORTED_RVA: 0x52ce250
        private void OnClick()
        {
            Clicked?.Invoke(ProviderType);
        }

        // PORTED_RVA: 0x52ce270
        public AuthProviderCellView()
        {
        }
    }
}
