// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitWindowContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public abstract class UiToolkitWindowContainer : VisualElement
    {
        // PORTED_RVA: 0x4d51394
        // PORTED_RVA: 0x4d5139c
        protected VisualTreeAsset VisualTreeAsset { get; private set; }

        // PORTED_RVA: 0x4d513a4
        public void Build(VisualTreeAsset visualTreeAsset, StyleSheet[] windowStyleSheets)
        {
            Clear();
            VisualTreeAsset = visualTreeAsset;
            if (visualTreeAsset != null)
            {
                visualTreeAsset.CloneTree(this);
            }

            if (windowStyleSheets != null)
            {
                for (int i = 0; i < windowStyleSheets.Length; i++)
                {
                    if (windowStyleSheets[i] != null)
                    {
                        styleSheets.Add(windowStyleSheets[i]);
                    }
                }
            }

            OnBind();
        }

        protected abstract void OnBind();

        // PORTED_RVA: 0x4d514c8
        public VisualTreeAsset FindTemplate(string templateName)
        {
            if (VisualTreeAsset == null)
            {
                return null;
            }

            foreach (VisualTreeAsset asset in VisualTreeAsset.templateDependencies)
            {
                if (asset != null && asset.name == templateName)
                {
                    return asset;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4d51798
        protected UiToolkitWindowContainer()
        {
        }
    }
}
