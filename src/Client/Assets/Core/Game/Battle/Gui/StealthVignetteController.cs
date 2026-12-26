// PORTED_CLASS: Assets.Core.Game.Battle.Gui.StealthVignetteController
namespace Assets.Core.Game.Battle.Gui
{
    public class StealthVignetteController : global::UnityEngine.MonoBehaviour, global::Assets.Core.Models.Effect.Views.ISelfDestroy
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _animation;
        private global::UnityEngine.Coroutine _coroutine;

        // PORTED_RVA: 0x4c813a8
        public void SelfDestroy()
        {
            _coroutine = StartCoroutine(DelayedDestroy());
        }

        // PORTED_RVA: 0x4c813d8
        // PORTED_RVA: 0x4c81478
        private global::System.Collections.IEnumerator DelayedDestroy()
        {
            _animation.PlayInvert();
            yield return new global::UnityEngine.WaitForSeconds(_animation.Duration);
            _coroutine = null;
            global::UnityEngine.Object.DestroyImmediate(gameObject);
        }

        // PORTED_RVA: 0x4c8146c
        public StealthVignetteController()
        {
        }
    }
}
