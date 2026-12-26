// PORTED_CLASS: Assets.Core.Any.IShowHideController
namespace Assets.Core.Any
{
    public interface IShowHideController : global::Common.ReactCore.IController
    {
        void Show();
        void Hide();
        global::System.Collections.IEnumerator WaitForShow();
        global::System.Collections.IEnumerator WaitForHide();
    }
}
