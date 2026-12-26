// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TrophyContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TrophyContainer : ConversionContainer
    {
        [SpaceAttribute]
        public CustomText TotalProgress;
        public GameObject ProgressTextPannel;
        public CustomText Description;
        public Image HeadIcon;
        public Image ExpiringTime;
        public StateElementBase FuelCellState;

        // PORTED_RVA: 0x5145370
        public TrophyContainer()
        {
        }
    }
}
