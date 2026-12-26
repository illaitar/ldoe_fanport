// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesProgressContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesProgressContainer : MonoBehaviour
    {
        public Localize Title;
        public Localize Description;
        public Localize SecondDescription;
        public CustomText ProgressText;

        // PORTED_RVA: 0x4cf8ee8
        public MercenariesProgressContainer()
        {
        }
    }
}
