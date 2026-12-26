// PORTED_CLASS: Assets.Core.Game.UI.SelectableDispatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI
{
    [RequireComponent(typeof(ISelectable))]
    public abstract class SelectableDispatcher : MonoBehaviour
    {
        // PORTED_RVA: 0x47fdbf0
        // PORTED_RVA: 0x47fdbf8
        protected ISelectable Selectable { get; private set; }

        // PORTED_RVA: 0x47fdc00
        private void Awake()
        {
            Selectable = GetComponent<ISelectable>();
            Selectable.Click += OnClick;
        }

        // PORTED_RVA: 0x47fdd18
        private void OnDestroy()
        {
            Selectable.Click -= OnClick;
            Selectable = null;
        }

        // PORTED_RVA: 0x47fdbdc
        protected virtual void OnClick()
        {
        }

        // PORTED_RVA: 0x47fdbe8
        protected SelectableDispatcher()
        {
        }
    }
}
