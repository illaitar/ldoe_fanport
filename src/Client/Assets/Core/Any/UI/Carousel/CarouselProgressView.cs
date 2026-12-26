// PORTED_CLASS: Assets.Core.Any.UI.Carousel.CarouselProgressView
using UnityEngine;

namespace Assets.Core.Any.UI.Carousel
{
    public abstract class CarouselProgressView : MonoBehaviour
    {
        public abstract void Setup(int elementCount);
        public abstract void SetActiveIndex(int elementIndex);

        // PORTED_RVA: 0x5334880
        protected CarouselProgressView()
        {
        }
    }
}
