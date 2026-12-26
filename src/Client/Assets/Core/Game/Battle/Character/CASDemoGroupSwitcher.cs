// PORTED_CLASS: Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Character
{
    public class CASDemoGroupSwitcher : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _header;
        [SerializeField]
        private Dropdown _dropdown;
        [SerializeField]
        private Button _leftTextureFormatButton;
        [SerializeField]
        private Button _rightTextureFormatButton;
        private string _id;
        private int _selectedIndex;
        private List<string> _items;

        // PORTED_RVA: 0x4bc042c
        public event EventHandler<int> OnChangeSelectIndex;

        // PORTED_RVA: 0x4bc058c
        public event EventHandler<int> OnClick;

        public string Id
        {
            // PORTED_RVA: 0x4bc06ec
            get => _id;
        }

        public int SelectedIndex
        {
            // PORTED_RVA: 0x4bc06f4
            get => _selectedIndex;
        }

        public string SelectedItem
        {
            // PORTED_RVA: 0x4bc06fc
            get => _items[_selectedIndex];
        }

        // PORTED_RVA: 0x4bc0750
        public void SetData(string id, List<string> items, int defaultIndex = 0)
        {
            _header.text = id;
            _id = id;
            _items = items;
            _selectedIndex = defaultIndex;
            _dropdown.ClearOptions();
            _dropdown.AddOptions(_items);
            _dropdown.value = _selectedIndex;
            _dropdown.onValueChanged.AddListener(value =>
            {
                _selectedIndex = value;
                OnChangeSelectIndex?.Invoke(this, value);
            });
            _leftTextureFormatButton.onClick.AddListener(MoveLeftTextureFormat);
            _rightTextureFormatButton.onClick.AddListener(MoveRightTextureFormat);
        }

        // PORTED_RVA: 0x4bc0938
        public void SelectItem(int index)
        {
            _dropdown.value = index;
        }

        // PORTED_RVA: 0x4bc0950
        private void MoveLeftTextureFormat()
        {
            _selectedIndex--;
            if (_selectedIndex < 0)
            {
                _selectedIndex = _items.Count - 1;
            }
            _dropdown.value = _selectedIndex;
        }

        // PORTED_RVA: 0x4bc09bc
        private void MoveRightTextureFormat()
        {
            _selectedIndex++;
            if (_selectedIndex >= _items.Count)
            {
                _selectedIndex = 0;
            }
            _dropdown.value = _selectedIndex;
        }

        // PORTED_RVA: 0x4bc0a2c
        public CASDemoGroupSwitcher()
        {
        }
    }
}
