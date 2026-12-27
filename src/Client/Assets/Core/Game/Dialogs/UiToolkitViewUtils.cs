// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitViewUtils
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal static class UiToolkitViewUtils
    {
        // PORTED_RVA: 0x4d511fc
        public static VisualElement Clone(VisualTreeAsset template, VisualElement parent)
        {
            if (template == null || parent == null)
            {
                return null;
            }

            TemplateContainer container = template.Instantiate();
            if (container.childCount == 0)
            {
                return null;
            }

            VisualElement child = container[0];
            parent.Add(child);
            return child;
        }

        // PORTED_RVA: 0x68cc598
        public static T Clone<T>(VisualTreeAsset template, VisualElement parent) where T : VisualElement
        {
            if (template == null || parent == null)
            {
                return null;
            }

            TemplateContainer container = template.Instantiate();
            if (container.childCount == 0)
            {
                return null;
            }

            T child = container[0] as T;
            if (child != null)
            {
                parent.Add(child);
            }

            return child;
        }

        // PORTED_RVA: 0x4d494d4
        public static void SetDisplayed(VisualElement element, bool isDisplayed)
        {
            if (element != null)
            {
                element.style.display = isDisplayed ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        // PORTED_RVA: 0x4d512cc
        public static void SetStateClass(VisualElement element, string prefix, int state, int count)
        {
            if (element == null)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                element.EnableInClassList($"{prefix}-{i}", i == state);
            }
        }

        // PORTED_RVA: 0x4d495c4
        public static void SetText(Label label, string value)
        {
            if (label != null)
            {
                label.text = value ?? string.Empty;
            }
        }
    }
}
