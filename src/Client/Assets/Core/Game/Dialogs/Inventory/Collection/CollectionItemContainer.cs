// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Collection.CollectionItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Collection
{
    public class CollectionItemContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform RootTransform;

        [Space]
        public Image ItemIcon;
        public Image Highlight;
        public CustomText CountLabel;

        [Space]
        public ScaleAnimation ScaleAnimation;

        // PORTED_RVA: 0x51467a0
        public CollectionItemContainer()
        {
        }
    }
}
