// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.EndGameShopCategoryButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class EndGameShopCategoryButtonContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4decbc8
        // PORTED_RVA: 0x4decbd0
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x4decbd8
        // PORTED_RVA: 0x4decbe0
        [field: SerializeField]
        public Button Button { get; private set; }

        // PORTED_RVA: 0x4decbe8
        // PORTED_RVA: 0x4decbf0
        [field: SerializeField]
        public StateElementBase ActiveState { get; private set; }

        // PORTED_RVA: 0x4decbf8
        // PORTED_RVA: 0x4decc00
        [field: SerializeField]
        public StateElementBase SelectedState { get; private set; }

        // PORTED_RVA: 0x4decc08
        // PORTED_RVA: 0x4decc10
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x4decc18
        // PORTED_RVA: 0x4decc20
        [field: SerializeField]
        public Localize Text { get; private set; }

        // PORTED_RVA: 0x4decc28
        // PORTED_RVA: 0x4decc30
        [field: SerializeField]
        public GameObject NewNotifyGo { get; private set; }

        // PORTED_RVA: 0x4decc38
        public EndGameShopCategoryButtonContainer()
        {
        }
    }
}
