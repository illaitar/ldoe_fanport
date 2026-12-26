// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input.TableViewFloatingDropdownController
using System;
using System.Collections.Generic;
using frame8.Logic.Misc.Other.Extensions;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input
{
    public class TableViewFloatingDropdownController : MonoBehaviour
    {
        private ITableViewFloatingDropdown _Dropdown;
        private Action<int> _CurrentCallback;
        private int _ValueToReturn = -1;
        private List<object> _Values = new List<object>();
        private List<string> _ValueNames = new List<string>();

        // PORTED_RVA: 0x9048aa4
        protected void Awake()
        {
            (transform as RectTransform).pivot = new Vector2(0f, 1f);
            _Dropdown = GetComponent(typeof(ITableViewFloatingDropdown)) as ITableViewFloatingDropdown;
            _Dropdown.Closed += OnDropdownClosed;
        }

        // PORTED_RVA: 0x9048c58
        public void InitWithEnum(Type enumType, bool sortByEnumNameInsteadOfValue = false, Action<List<object>> valuesFilter = null)
        {
            if (enumType == null || !enumType.IsEnum)
            {
                enumType = null;
                ClearOptionsAndTypes();
                return;
            }

            var enumValues = Enum.GetValues(enumType);
            var values = new List<object>();
            var names = new List<string>();
            for (int i = 0; i < enumValues.Length; i++)
            {
                int val = (int)enumValues.GetValue(i);
                values.Add(val);
                names.Add(Enum.GetName(enumType, val));
            }

            if (valuesFilter != null)
                valuesFilter(values);

            if (sortByEnumNameInsteadOfValue)
                values.Sort((a, b) => string.Compare(Enum.GetName(enumType, a), Enum.GetName(enumType, b), StringComparison.CurrentCulture));
            else
                values.Sort();

            InitWithValues(values, names);
        }

        // PORTED_RVA: 0x9049234
        public void ShowFloating(RectTransform atParent, Action<object> onValueSelected, object invalidValue)
        {
            ShowFloating(atParent, i =>
            {
                if (onValueSelected == null)
                    return;

                if (_Values != null && i < _Values.Count)
                {
                    object value = i == -1 ? invalidValue : _Values[i];
                    onValueSelected(value);
                }
            });
        }

        // PORTED_RVA: 0x904908c
        public void ClearOptionsAndTypes()
        {
            _Values.Clear();
            _ValueNames.Clear();
            _Dropdown.ClearOptions();
        }

        // PORTED_RVA: 0x90498b8
        public void Hide()
        {
            _Dropdown.Hide();
        }

        // PORTED_RVA: 0x90491a0
        private void InitWithValues(IList<object> values, IList<string> names)
        {
            ClearOptionsAndTypes();
            _Values.AddRange(values);
            _ValueNames.AddRange(names);
        }

        // PORTED_RVA: 0x9049334
        private void ShowFloating(RectTransform atParent, Action<int> onSelected)
        {
            _CurrentCallback = onSelected;
            _ValueToReturn = -1;
            _Dropdown.onValueChanged.RemoveListener(OnValueChanged);

            gameObject.SetActive(true);
            transform.position = atParent.position;

            _Dropdown.ClearOptions();
            var options = new List<string>(_ValueNames);
            options.Add("<Close>");
            _Dropdown.AddOptions(options);
            _Dropdown.value = options.Count - 1;
            _Dropdown.Show();

            _Dropdown.onValueChanged.AddListener(OnValueChanged);

            var rt = transform as RectTransform;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, atParent.rect.width);
            rt.TryClampPositionToParentBoundary();
        }

        // PORTED_RVA: 0x904995c
        private void OnValueChanged(int value)
        {
            if (value == _Dropdown.OptionsCount - 1)
                value = -1;

            _ValueToReturn = value;
            _Dropdown.onValueChanged.RemoveListener(OnValueChanged);
            _Dropdown.Hide();
        }

        // PORTED_RVA: 0x9049b5c
        private void OnDropdownClosed()
        {
            gameObject.SetActive(false);
            if (_CurrentCallback == null)
                return;

            var cb = _CurrentCallback;
            _CurrentCallback = null;
            cb(_ValueToReturn);
        }

        // PORTED_RVA: 0x9049bc4
        public TableViewFloatingDropdownController()
        {
        }
    }
}
