// PORTED_CLASS: Assets.Core.Any.Tween.CircleSelectAreaAlphaAnimation
using Assets.Core.Sync.Views.Battle.SelectArea;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class CircleSelectAreaAlphaAnimation : BaseNumberAnimation
    {
        [SerializeField]
        private CircleSelectAreaView _view;

        // PORTED_RVA: 0x5335340
        protected override void SetNumber(float value)
        {
            _view.SetAlphaColor(value);
            _view.SetPropertyBlock();
        }

        // PORTED_RVA: 0x5335370
        public CircleSelectAreaAlphaAnimation()
        {
        }
    }
}
