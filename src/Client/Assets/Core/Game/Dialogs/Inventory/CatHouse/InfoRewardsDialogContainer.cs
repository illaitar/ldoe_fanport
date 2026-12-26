// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.InfoRewardsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class InfoRewardsDialogContainer : MonoBehaviour
    {
        public CustomText Title;
        public RectTransform[] GroupsParents;
        public CustomText[] GroupsTitles;

        // PORTED_RVA: 0x5163828
        public InfoRewardsDialogContainer()
        {
        }
    }
}
