// PORTED_CLASS: Assets.Core.Models.Cats.CatIconInfo
using UnityEngine;

namespace Assets.Core.Models.Cats
{
    public class CatIconInfo
    {
        // PORTED_RVA: 0x5e636dc, 0x5e636e4
        public Sprite Icon { get; private set; }

        // PORTED_RVA: 0x5e636ec, 0x5e636f4
        public Sprite ColorIcon { get; private set; }

        // PORTED_RVA: 0x5e636fc, 0x5e63704
        public Sprite CollarIcon { get; private set; }

        // PORTED_RVA: 0x5e6370c, 0x5e63714
        public int CollarPositionState { get; private set; }

        // PORTED_RVA: 0x5e6371c, 0x5e63724
        public bool IsKitten { get; private set; }

        // PORTED_RVA: 0x5e6372c
        public CatIconInfo(Sprite icon, Sprite colorIcon, Sprite collarIcon, int collarPositionState, bool isKitten)
        {
            Icon = icon;
            ColorIcon = colorIcon;
            CollarIcon = collarIcon;
            CollarPositionState = collarPositionState;
            IsKitten = isKitten;
        }
    }
}
