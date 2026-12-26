// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatRewardsInfoDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Features.InfoView;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatRewardsInfoDialogContainer : MonoBehaviour
    {
        public CustomText Title;
        public CatRewardsTabContainer[] TabsContainers;
        public InfoItemListOSAAdapter OsaAdapter;

        // PORTED_RVA: 0x5165190
        public CatRewardsInfoDialogContainer()
        {
        }
    }
}
