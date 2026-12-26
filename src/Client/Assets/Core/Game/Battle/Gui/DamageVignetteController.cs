// PORTED_CLASS: Assets.Core.Game.Battle.Gui.DamageVignetteController
namespace Assets.Core.Game.Battle.Gui
{
    public class DamageVignetteController : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.UI.Image Image;
        public global::UnityEngine.CanvasRenderer ImageRenderer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve Curve;
        public float Speed = 2f;
        private float _alpha;

        // PORTED_RVA: 0x4c80bac
        public void Awake()
        {
            _alpha = 0f;
            ImageRenderer.SetAlpha(0f);
            if (Image != null)
            {
                Image.color = global::UnityEngine.Color.white;
            }
        }

        // PORTED_RVA: 0x4c80bf0
        public void Show()
        {
            _alpha = 1f;
        }

        // PORTED_RVA: 0x4c80bfc
        public void ShowInstant()
        {
            _alpha = 0f;
            ImageRenderer.SetAlpha(1f);
        }

        // PORTED_RVA: 0x4c80c20
        private void Update()
        {
            if (_alpha > 0f)
            {
                _alpha = global::UnityEngine.Mathf.Clamp01(_alpha - global::UnityEngine.Time.deltaTime / Speed);
                ImageRenderer.SetAlpha(Curve.Evaluate(_alpha));
            }
        }

        // PORTED_RVA: 0x4c80ca4
        public DamageVignetteController()
        {
        }
    }
}
