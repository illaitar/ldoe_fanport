// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsListViewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestsListViewContainer : MonoBehaviour
    {
        public RectTransform ItemsRoot;
        public RectTransform Viewport;
        public ScrollRect ScrollRect;
        public Button ExpandButton;
        public StateGroup ExpandStateGroup;
        public GameObject Notify;

        // PORTED_RVA: 0x5c6d894
        public void SetActive(bool isVisible)
        {
            gameObject.SetSafeActive(isVisible);
        }

        // PORTED_RVA: 0x5c6d8b4
        public QuestsListViewContainer()
        {
        }
    }
}
