// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public List<SummonBossItemController> Bosses;
        public CustomText Timer;
        public Button FightButton;

        // PORTED_RVA: 0x5097930
        public SummonBossDialogContainer()
        {
        }
    }
}
