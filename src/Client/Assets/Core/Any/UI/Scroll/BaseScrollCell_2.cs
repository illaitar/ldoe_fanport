// PORTED_CLASS: Assets.Core.Any.UI.Scroll.BaseScrollCell`2
using UnityEngine;

namespace Assets.Core.Any.UI.Scroll
{
    public abstract class BaseScrollCell<TItemData, TContext> : MonoBehaviour
        where TContext : class, new()
    {
        // PORTED_RVA: 0x7f86c50
        public int Index { get; set; } = -1;

        // PORTED_RVA: 0x7f86c60
        public virtual bool IsVisible => gameObject.activeSelf;

        // PORTED_RVA: 0x7f86c84
        protected TContext Context { get; private set; }

        // PORTED_RVA: 0x7f86c94
        public virtual void SetContext(TContext context)
        {
            Context = context;
        }

        // PORTED_RVA: 0x7f86c9c
        public virtual void Initialize()
        {
        }

        // PORTED_RVA: 0x7f86ca0
        public virtual void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public abstract void UpdateContent(TItemData itemData);

        public abstract void UpdatePosition(float position);

        // PORTED_RVA: 0x7f86ccc
        protected BaseScrollCell()
        {
        }
    }
}
