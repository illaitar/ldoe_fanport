// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input.TableViewFloatingDropdown
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input
{
    public class TableViewFloatingDropdown : Dropdown, ITableViewFloatingDropdown
    {
        public event Action Closed;

        public int OptionsCount
        {
            // PORTED_RVA: 0x90488ac
            get => options.Count;
        }

        UnityEvent<int> ITableViewFloatingDropdown.onValueChanged
        {
            // PORTED_RVA: 0x90488fc
            get => base.onValueChanged;
        }

        public new DropdownEvent onValueChanged
        {
            // PORTED_RVA: 0x9048904
            get => throw new InvalidOperationException("FloatingDropdown.onValueChanged: Not available for this class");
            // PORTED_RVA: 0x9048950
            set => throw new InvalidOperationException("FloatingDropdown.onValueChanged: Not available for this class");
        }

        int ITableViewFloatingDropdown.value
        {
            // PORTED_RVA: 0x9048a7c
            get => base.value;
            // PORTED_RVA: 0x9048a84
            set => base.value = value;
        }

        // PORTED_RVA: 0x904899c
        public new void Show()
        {
            throw new InvalidOperationException("FloatingDropdown.Show() Not available for this class ");
        }

        // PORTED_RVA: 0x90489e8
        void ITableViewFloatingDropdown.Show()
        {
            base.Show();
        }

        // PORTED_RVA: 0x90489f0
        protected override void DestroyDropdownList(GameObject dropdownList)
        {
            base.DestroyDropdownList(dropdownList);
            if (Closed != null)
                Closed();
        }

        // PORTED_RVA: 0x9048a24
        public TableViewFloatingDropdown()
        {
        }

        // PORTED_RVA: 0x9048a8c
        void ITableViewFloatingDropdown.ClearOptions()
        {
            base.ClearOptions();
        }

        // PORTED_RVA: 0x9048a94
        void ITableViewFloatingDropdown.AddOptions(List<string> options)
        {
            base.AddOptions(options);
        }

        // PORTED_RVA: 0x9048a9c
        void ITableViewFloatingDropdown.Hide()
        {
            base.Hide();
        }
    }
}
