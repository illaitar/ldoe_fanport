// PORTED_CLASS: Assets.Core.Any.UI.Scroll.BaseScrollCell`1
namespace Assets.Core.Any.UI.Scroll
{
    public abstract class BaseScrollCell<TItemData> : BaseScrollCell<TItemData, NullContext>
    {
        // PORTED_RVA: 0x7f86c1c
        public sealed override void SetContext(NullContext context)
        {
            base.SetContext(context);
        }

        // PORTED_RVA: 0x7f86c3c
        protected BaseScrollCell()
        {
        }
    }
}
