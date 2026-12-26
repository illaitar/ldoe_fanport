// PORTED_CLASS: Assets.Core.Models.Characters.CharacterHidingObjectsData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Characters
{
    public class CharacterHidingObjectsData
    {
        private int _mask;

        // PORTED_RVA: 0x5e38150
        // PORTED_RVA: 0x5e381ec
        public event Action MaskChanged;

        // PORTED_RVA: 0x5e38288
        // PORTED_RVA: 0x5e38290
        public int Mask
        {
            get => _mask;
            set
            {
                _mask = value;
                MaskChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x5e382b0
        // PORTED_RVA: 0x5e382b8
        public Dictionary<string, int> HidingObjects { get; private set; }

        // PORTED_RVA: 0x5e384fc
        public CharacterHidingObjectsData()
        {
            HidingObjects = new Dictionary<string, int>();
        }

        // PORTED_RVA: 0x5e382c0
        public void Init()
        {
            Mask = 0;
            HidingObjects.Clear();
        }

        // PORTED_RVA: 0x5e3832c
        public void RegisterHidingObjectEnter(string hidingObjectId)
        {
            int count = HidingObjects.TryGetValue(hidingObjectId, out int current) ? current + 1 : 1;
            HidingObjects[hidingObjectId] = count;
        }

        // PORTED_RVA: 0x5e383dc
        public void RegisterHidingObjectExit(string hidingObjectId)
        {
            if (HidingObjects.TryGetValue(hidingObjectId, out int current))
            {
                HidingObjects[hidingObjectId] = Math.Max(0, current - 1);
            }
        }

        // PORTED_RVA: 0x5e38480
        public bool IsInsideHidingObject()
        {
            return _mask > 0;
        }

        // PORTED_RVA: 0x5e38490
        public void Dispose()
        {
            Mask = 0;
            HidingObjects.Clear();
        }
    }
}
