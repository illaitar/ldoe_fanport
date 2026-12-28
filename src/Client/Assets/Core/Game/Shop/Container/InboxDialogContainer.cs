// PORTED_CLASS: Assets.Core.Game.Shop.Container.InboxDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inbox;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Game.Shop.Controllers.InboxItems;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.Container
{
    public class InboxDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform ContentRoot;
        public ScrollRect ContentScrollRect;
        public InfinityInboxScrollView InfinityScroll;
        public Button CloseButton;
        public Button BackgroundButton;
        public Animation DialogAnimation;
        public GameObject InboxEmptyPanel;
        public List<InboxFilterTabContainer> TabContainers;
        public TMP_Dropdown Dropdown;
        public InboxSearchView SearchView;
        public StateElementBase SearchNotFoundState;
        public StateCanvasGroup StateCanvasGroup;

        // PORTED_RVA: 0x49f919c
        public void SetCanvasGroupActive(bool isActive)
        {
            StateCanvasGroup.State = isActive ? 1 : 0;
        }

        // PORTED_RVA: 0x49f91bc
        public InboxDialogContainer()
        {
        }
    }
}
