// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationEffectView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationEffectView : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private Image _icon;

        [SerializeField]
        private CustomText _effectProtectionValue;

        // PORTED_RVA: 0x5005ab0
        public void Draw(Sprite sprite, double effectProtectionValue)
        {
            _icon.sprite = sprite;
            _effectProtectionValue.text = ((int)effectProtectionValue).ToString();
            _root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5005cd4
        public void Hide()
        {
            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5005ce0
        public LocationEffectView()
        {
        }
    }
}
