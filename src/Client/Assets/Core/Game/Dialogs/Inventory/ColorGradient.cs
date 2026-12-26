// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ColorGradient
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    [Serializable]
    public class ColorGradient
    {
        [SerializeField]
        private int _count;

        [SerializeField]
        private Color _color;

        // PORTED_RVA: 0x502bf68
        public Color Color => _color;

        // PORTED_RVA: 0x502bf74
        public int Count => _count;

        // PORTED_RVA: 0x502bf7c
        public ColorGradient()
        {
        }
    }
}
