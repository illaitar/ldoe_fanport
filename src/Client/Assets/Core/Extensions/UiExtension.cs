// PORTED_CLASS: Assets.Core.Extensions.UiExtension
namespace Assets.Core.Extensions
{
    public static class UiExtension
    {
        // PORTED_RVA: 0x5b60b0c
        public static void FillStackPrices(this global::Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.IStackPricesContainer container, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DomainSpecificLanguage.Price.IInventoryStacksPrice price, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.InventoryModels.IInventories> inventories)
        {
            int index = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Extensions.IntPrivate> stack in price.Stacks)
            {
                int required = stack.Value.GetValue();
                global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView view = manager.References.InventoryStackViews[stack.Key];
                container.Prices[index].ResourceIcon.sprite = manager.LoadManager.GetSprite(view.Sprite);
                container.Prices[index].ResourceRequiredAmount.text = string.Format("/{0}", required.ToString());
                container.Prices[index].ResourceState.State = 0;
                int totalAmount = 0;
                foreach (global::Assets.Core.Models.InventoryModels.IInventories inventory in inventories)
                {
                    totalAmount += inventory.GetStackAmount(stack.Key);
                }
                container.Prices[index].ResourceAmount.text = totalAmount.ToString();
                container.Prices[index].ResourceAmountState.State = (totalAmount < required) ? 1 : 0;
                index++;
                if (index >= container.Prices.Count)
                {
                    break;
                }
            }
            for (; index < container.Prices.Count; index++)
            {
                container.Prices[index].ResourceState.State = 1;
            }
        }

        // PORTED_RVA: 0x5b61a44
        public static void SetAlpha(this global::UnityEngine.UI.Graphic icon, float alpha)
        {
            global::UnityEngine.Color color = icon.color;
            color.a = global::UnityEngine.Mathf.Clamp01(alpha);
            icon.color = color;
        }

        // PORTED_RVA: 0x5b61aa0
        public static void TrySetPreparedColor(this global::UnityEngine.UI.Graphic target, global::UnityEngine.Color color)
        {
            if (target == null)
            {
                return;
            }
            target.color = color;
        }

        // PORTED_RVA: 0x5b61b60
        public static void SetPreparedColor(this global::UnityEngine.UI.Image image, global::UnityEngine.Color color)
        {
            if (image == null)
            {
                return;
            }
            image.color = color;
        }

        // PORTED_RVA: 0x5b61c20
        public static void SetMaterial(this global::UnityEngine.UI.Image image, global::UnityEngine.Sprite spriteItem, global::Assets.Core.Manager.GameManager manager, string overridenMaterialId, global::UnityEngine.Material defaultMaterial)
        {
            if (string.IsNullOrEmpty(overridenMaterialId))
            {
                _ = spriteItem != null;
                return;
            }
            image.material = manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Shop).Get<global::UnityEngine.Material>(overridenMaterialId);
        }

        // PORTED_RVA: 0x5b61d08
        public static void SetNotEvenColor(this global::Assets.Core.Sync.Views.Inventories.IItemView item, global::UnityEngine.Color color)
        {
            global::UnityEngine.Color32 c = color;
            item.SetColor(new global::UnityEngine.Color32(FormatColorToNotEven(c.r), FormatColorToNotEven(c.g), FormatColorToNotEven(c.b), c.a));
        }

        // PORTED_RVA: 0x5b61e30
        public static void SetNotEvenColor(this global::UnityEngine.UI.Graphic image, global::UnityEngine.Color color)
        {
            global::UnityEngine.Color32 c = color;
            image.color = new global::UnityEngine.Color32(FormatColorToNotEven(c.r), FormatColorToNotEven(c.g), FormatColorToNotEven(c.b), c.a);
        }

        // PORTED_RVA: 0x5b61ea4
        public static global::UnityEngine.Color GetPreparedColor(global::UnityEngine.Color color, global::UnityEngine.Color spriteItemColor)
        {
            global::UnityEngine.Color32 c = color;
            byte r = FormatColorToNotEven(c.r);
            byte g = FormatColorToNotEven(c.g);
            byte b = FormatColorToNotEven(c.b);
            if (spriteItemColor == global::UnityEngine.Color.red)
            {
                r = FormatColorToEven(c.r);
            }
            else if (spriteItemColor == global::UnityEngine.Color.green)
            {
                g = FormatColorToEven(c.g);
            }
            else if (spriteItemColor == global::UnityEngine.Color.blue)
            {
                b = FormatColorToEven(c.b);
            }
            return new global::UnityEngine.Color32(r, g, b, c.a);
        }

        // PORTED_RVA: 0x5b61fb8
        public static global::UnityEngine.Color GetPreparedColor(global::UnityEngine.Color color, int colorChannel)
        {
            global::UnityEngine.Color32 c = color;
            byte r = FormatColorToNotEven(c.r);
            byte g = FormatColorToNotEven(c.g);
            byte b = FormatColorToNotEven(c.b);
            if (colorChannel == 0)
            {
                r = FormatColorToEven(c.r);
            }
            else if (colorChannel == 1)
            {
                g = FormatColorToEven(c.g);
            }
            else if (colorChannel == 2)
            {
                b = FormatColorToEven(c.b);
            }
            return new global::UnityEngine.Color32(r, g, b, c.a);
        }

        // PORTED_RVA: 0x5b62044
        public static global::UnityEngine.Vector3 GetItemPositionRelativeRoot(global::UnityEngine.Transform root, global::UnityEngine.Transform item)
        {
            if (item == root)
            {
                return global::UnityEngine.Vector3.zero;
            }
            return item.localPosition + GetItemPositionRelativeRoot(root, item.parent);
        }

        // PORTED_RVA: 0x5b61e28
        private static byte FormatColorToNotEven(int colorChannelInt)
        {
            return (byte)(colorChannelInt | 1);
        }

        // PORTED_RVA: 0x5b61fb0
        private static byte FormatColorToEven(int colorChannelInt)
        {
            return (byte)(colorChannelInt & ~1);
        }

        // PORTED_RVA: 0x5b62144
        private static int GetClearColorChannel(float colorChannel, int startAccuracy, out int accuracy)
        {
            int num = (int)colorChannel * startAccuracy;
            while (num % 10 == 0)
            {
                num /= 10;
                startAccuracy /= 10;
            }
            accuracy = startAccuracy;
            return num;
        }
    }
}
