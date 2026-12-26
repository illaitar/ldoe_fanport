// PORTED_CLASS: Assets.Core.Any.Tween.CircleSelectAreaAnimation
using Assets.Core.Sync.Views.Battle.SelectArea;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class CircleSelectAreaAnimation : BaseNumberAnimation
    {
        [SerializeField]
        private CircleSelectAreaView _view;

        // PORTED_RVA: 0x5335374
        protected override void SetNumber(float value)
        {
            _view.SetOuterRadius(value);
            _view.SetPropertyBlock();
        }

        // PORTED_RVA: 0x53353a4
        public CircleSelectAreaAnimation()
        {
        }
    }
}
