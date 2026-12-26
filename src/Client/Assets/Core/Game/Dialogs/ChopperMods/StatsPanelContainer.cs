// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.StatsPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class StatsPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public Localize Caption;
        public CustomText LevelNumberLabel;
        public List<StatPanelController> StatPanelControllers;

        // PORTED_RVA: 0x5275244
        public StatsPanelContainer()
        {
        }
    }
}
