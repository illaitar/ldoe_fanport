// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.Selectables
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    [Serializable]
    public class Selectables
    {
        [SerializeField]
        private Selectable _Up;
        [SerializeField]
        private Selectable _Down;
        [SerializeField]
        private Selectable _Left;
        [SerializeField]
        private Selectable _Right;
        [Tooltip("Whether to set the corresponding Left/Right/Up/Down Selectables to point back this ScrollView (eg. the Down selectable's Up property will be <this> ScrollView). This also overrides the Selectables' navigation mode to 'Explicit'")]
        [SerializeField]
        private bool _SyncAllProvidedSelectables = true;

        public Selectable Up
        {
            // PORTED_RVA: 0x9037d60
            get => _Up;
        }

        public Selectable Down
        {
            // PORTED_RVA: 0x9037d68
            get => _Down;
        }

        public Selectable Left
        {
            // PORTED_RVA: 0x9037d70
            get => _Left;
        }

        public Selectable Right
        {
            // PORTED_RVA: 0x9037d78
            get => _Right;
        }

        public bool SyncAllProvidedSelectables
        {
            // PORTED_RVA: 0x9037d80
            get => _SyncAllProvidedSelectables;
        }

        // PORTED_RVA: 0x9037d88
        internal void SyncProvidedSelectables(Selectable target)
        {
            if (_Up)
            {
                var nav = _Up.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnDown = target;
                _Up.navigation = nav;
            }
            if (_Down)
            {
                var nav = _Down.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnUp = target;
                _Down.navigation = nav;
            }
            if (_Left)
            {
                var nav = _Left.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnRight = target;
                _Left.navigation = nav;
            }
            if (_Right)
            {
                var nav = _Right.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnLeft = target;
                _Right.navigation = nav;
            }
        }

        // PORTED_RVA: 0x9037ff8
        public Selectables()
        {
        }
    }
}
