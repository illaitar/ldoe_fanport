// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.BravoTerminalDialogButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Terminal
{
    public class BravoTerminalDialogButtonController : MonoBehaviour
    {
        // PORTED_RVA: 0x4dd3bc8
        // PORTED_RVA: 0x4dd4064
        public event Action<int> OnButtonClick;

        [SerializeField]
        private Button Button;
        [SerializeField]
        private StateGroup StateGroup;
        [SerializeField]
        private CustomText Name;
        [SerializeField]
        private Image Icon;
        private int _index;
        private LocationModel _location;
        private string _trigger;
        private bool _collectionComplete;

        // PORTED_RVA: 0x4dd391c
        public void Init(int index, LocationModel location, IResource resource, string trigger)
        {
            _location = location;
            _index = index;
            _collectionComplete = Math.Abs(resource.GetAmount()) > 0.0;
            _trigger = trigger;
            Button.onClick.AddListener(ButtonClick);
        }

        // PORTED_RVA: 0x4dd3aa8
        public void SetView(Sprite sprite, string nameTerm)
        {
            Icon.sprite = sprite;
            Name.text = LocalizationManager.GetTermTranslation(nameTerm);
        }

        // PORTED_RVA: 0x4dd3b64
        public void UpdateState()
        {
            if (!_collectionComplete)
            {
                StateGroup.State = 2;
                return;
            }
            StateGroup.State = _location.CheckTrigger(_trigger) ? 0 : 1;
        }

        // PORTED_RVA: 0x4dd4b70
        private void ButtonClick()
        {
            if (!_collectionComplete)
            {
                return;
            }
            OnButtonClick?.Invoke(_index);
        }

        // PORTED_RVA: 0x4dd3fd4
        public void Dispose()
        {
            Button.onClick.RemoveListener(ButtonClick);
        }

        // PORTED_RVA: 0x4dd4b98
        public BravoTerminalDialogButtonController()
        {
        }
    }
}
