// PORTED_CLASS: Assets.Core.Game.Dialogs.NewBlueprints.BlueprintPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.NewBlueprints
{
    public class BlueprintPreviewController : ControllerBase
    {
        public GameObject Root;
        public Image Icon;

        // PORTED_RVA: 0x4fad9bc
        public void Init(GameManager manager, InventoryStackView description)
        {
            if (InitedController)
            {
                return;
            }

            Root.SetSafeActive(true);
            Icon.sprite = manager.LoadManager.GetSprite(description.Sprite);
            Icon.SetNativeSize();
            CallInited();
        }

        // PORTED_RVA: 0x4fada58
        public override void Dispose()
        {
            Root.SetSafeActive(false);
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
        }

        // PORTED_RVA: 0x4fada90
        public BlueprintPreviewController()
        {
        }
    }
}
