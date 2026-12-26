// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.SelectionWatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public class SelectionWatcher
    {
        // PORTED_RVA: 0x9031c7c
        // PORTED_RVA: 0x90328bc
        // PORTED_RVA: 0x90328d0
        // PORTED_RVA: 0x90328f8
        public delegate void NewObjectSelectedDelegate(GameObject lastGO, GameObject newGO);

        // PORTED_RVA: 0x9031d30
        // PORTED_RVA: 0x90325cc
        public event NewObjectSelectedDelegate NewObjectSelected;

        // PORTED_RVA: 0x9032668
        // PORTED_RVA: 0x9032670
        public bool Enabled { get; set; }

        // PORTED_RVA: 0x9032678
        // PORTED_RVA: 0x9032680
        private GameObject LastSelectedObject { get; set; }

        // PORTED_RVA: 0x9031e08
        public void OnUpdate()
        {
            CheckNewObjectSelection();
        }

        // PORTED_RVA: 0x9032688
        private bool CheckNewObjectSelection()
        {
            var last = LastSelectedObject;
            if (!Enabled)
            {
                LastSelectedObject = null;
                return last != LastSelectedObject;
            }

            var curSelected = GetCurrentlySelectedObject();
            if (!curSelected)
            {
                LastSelectedObject = null;
                return last != LastSelectedObject;
            }

            if (LastSelectedObject != curSelected)
            {
                if (curSelected)
                    OnNewObjectSelected(curSelected);
                LastSelectedObject = curSelected;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x90327d4
        private GameObject GetCurrentlySelectedObject()
        {
            return EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
        }

        // PORTED_RVA: 0x9032890
        private void OnNewObjectSelected(GameObject curSelected)
        {
            NewObjectSelected(LastSelectedObject, curSelected);
        }

        // PORTED_RVA: 0x9031c74
        public SelectionWatcher()
        {
        }
    }
}
