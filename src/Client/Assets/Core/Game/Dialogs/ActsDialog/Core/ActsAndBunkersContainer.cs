// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsAndBunkersContainer
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsAndBunkersContainer : MonoBehaviour
    {
        public GameObject Root;
        public ActsPanel ActsPanel;
        public BunkersPanel BunkersPanel;
        public ChaptersPanel ChaptersPanel;
        public Button CloseButton;
        public BottomPanelContainer BottomPanelContainer;

        // PORTED_RVA: 0x52e6614
        public ActsAndBunkersContainer()
        {
        }
    }
}
