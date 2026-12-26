// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportPaintsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportPaintsDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform RootTransform;
        public DescriptionController DescriptionController;
        public PaintSelectionController PaintSelectionController;
        public PaintingBottomPanelController PaintingBottomPanelController;
        public ModelPreviewController PreviewController;
        public ScrollRect PaintsScroll;
        public Button CloseButton;

        // PORTED_RVA: 0x52774a4
        public TransportPaintsDialogContainer()
        {
        }
    }
}
