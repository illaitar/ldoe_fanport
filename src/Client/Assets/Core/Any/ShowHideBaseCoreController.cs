// PORTED_CLASS: Assets.Core.Any.ShowHideBaseCoreController
using System.Collections;
using Common.ReactCore;

namespace Assets.Core.Any
{
    public abstract class ShowHideBaseCoreController : BaseCoreController, IShowHideController, IController
    {
        // PORTED_RVA: 0x53171c8
        protected bool _isShown { get; private set; }

        // PORTED_RVA: 0x53171d0
        public void Show()
        {
            if (!_isShown)
            {
                _isShown = true;
                OnShow();
            }
        }

        protected abstract void OnShow();

        protected abstract void OnHide();

        // PORTED_RVA: 0x53171f0
        public virtual IEnumerator WaitForShow()
        {
            yield break;
        }

        // PORTED_RVA: 0x5317270
        public virtual IEnumerator WaitForHide()
        {
            yield break;
        }

        // PORTED_RVA: 0x53172f0
        public void Hide()
        {
            if (_isShown)
            {
                _isShown = false;
                OnHide();
            }
        }

        // PORTED_RVA: 0x5317310
        protected ShowHideBaseCoreController()
        {
        }
    }
}
