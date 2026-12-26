// PORTED_CLASS: Assets.Core.Any.Tween.LineSelectAreaAnimation
using Assets.Core.Sync.Views.Battle.SelectArea;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class LineSelectAreaAnimation : BaseNumberAnimation
    {
        [SerializeField]
        private LineSelectAreaView _view;

        // PORTED_RVA: 0x533603c
        protected override void SetNumber(float value)
        {
            _view.SetLength(value);
            _view.SetPropertyBlock();
        }

        // PORTED_RVA: 0x533606c
        public LineSelectAreaAnimation()
        {
        }
    }
}
