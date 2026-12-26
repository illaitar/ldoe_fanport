// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.StatPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class StatPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public CustomText Level;
        public CustomText Label;
        public Image BaseAmountFill;
        public Image CurrentAmountFill;
        public Image ModuleAmountFill;

        // PORTED_RVA: 0x5274af0
        public StatPanelContainer()
        {
        }
    }
}
