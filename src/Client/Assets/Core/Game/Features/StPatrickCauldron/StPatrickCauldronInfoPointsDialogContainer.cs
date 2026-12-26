// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronInfoPointsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronInfoPointsDialogContainer : MonoBehaviour
    {
        public CustomText Title;
        public RectTransform GroupsParent;
        public GameObject ItemInfoPointsTemplate;

        // PORTED_RVA: 0x4865858
        public StPatrickCauldronInfoPointsDialogContainer()
        {
        }
    }
}
