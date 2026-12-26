// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.DurabilityStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class DurabilityStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack>
    {
        private static global::UnityEngine.Color32 _normalColor = new global::UnityEngine.Color32(39, 97, 97, 255);
        private static global::UnityEngine.Color32 _brokenColor = new global::UnityEngine.Color32(163, 45, 33, 255);
        private const float BrokenTrigger = 0.25f;

        // PORTED_RVA: 0x509a698
        public DurabilityStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509a710
        public override void Activate()
        {
            base.Activate();
            Container.DurabilityGo.SetActive(true);
            Stack.DurabilityChanged += StackOnDurabilityChanged;
            UpdateDurability();
            Container.Icon.rectTransform.anchoredPosition = new global::UnityEngine.Vector2(4f, 0f);
        }

        // PORTED_RVA: 0x509aaec
        private void StackOnDurabilityChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x509a87c
        private void UpdateDurability()
        {
            if (Container.DurabilityBar == null)
            {
                return;
            }
            var fillAmount = (float)Stack.Durability / Stack.GetMaximumDurability();
            global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.DurabilityBar, fillAmount >= BrokenTrigger ? _normalColor : _brokenColor);
            Container.DurabilityBar.fillAmount = fillAmount;
            UpdateBrokenDurabilityBar(Stack);
        }

        // PORTED_RVA: 0x509aaf0
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            DisableBrokenDurabilityBar();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.DurabilityGo, state);
            Container.Icon.rectTransform.anchoredPosition = state ? new global::UnityEngine.Vector2(4f, 0f) : global::UnityEngine.Vector2.zero;
        }

        // PORTED_RVA: 0x509abbc
        public override void Deactivate()
        {
            Container.DurabilityGo.SetActive(false);
            DisableBrokenDurabilityBar();
            Container.Icon.rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
            Stack.DurabilityChanged -= StackOnDurabilityChanged;
            base.Deactivate();
        }
    }
}
