// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.ResearchItemsPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using Assets.Core.Game.Dialogs.Craft.InfinityScroll;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class ResearchItemsPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        public InfinityCraftScrollView ScrollView;
        public ScrollRect ContentScrollRect;
        public RectTransform SectionsContent;

        // PORTED_RVA: 0x5222054
        public ResearchItemsPanelContainer()
        {
        }
    }
}
