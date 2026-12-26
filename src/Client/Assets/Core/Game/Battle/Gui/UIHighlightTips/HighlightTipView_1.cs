// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipView`1
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public abstract class HighlightTipView<T> : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView, global::System.IDisposable
    {
        protected readonly global::Assets.Core.Models.Entity.EntityContext _context;

        // PORTED_RVA: 0x6c9725c
        // PORTED_RVA: 0x6c97264
        protected T HighlightDescription { get; private set; }

        // PORTED_RVA: 0x6c9726c
        protected HighlightTipView(T highlightDescription, global::Assets.Core.Models.Entity.EntityContext context)
        {
            HighlightDescription = highlightDescription;
            _context = context;
        }

        // PORTED_RVA: 0x6c972b0
        public void Update(double deltaTime)
        {
            OnUpdate();
        }

        // PORTED_RVA: 0x6c972bc
        public void Show()
        {
            OnShow();
        }

        // PORTED_RVA: 0x6c972c8
        public void Hide()
        {
            OnHide();
        }

        protected abstract void OnUpdate();
        protected abstract void OnShow();
        protected abstract void OnHide();

        // PORTED_RVA: 0x6c972d4
        public void Dispose()
        {
            OnDispose();
        }

        protected abstract void OnDispose();
    }
}
